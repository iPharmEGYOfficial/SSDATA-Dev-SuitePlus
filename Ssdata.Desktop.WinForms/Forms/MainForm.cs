using Ssdata.Desktop.WinForms.Models;
using Ssdata.Desktop.WinForms.Services;

namespace Ssdata.Desktop.WinForms.Forms;

public partial class MainForm : Form
{
    private readonly ApiClientService _api;
    private bool _isRefreshing;

    private sealed record ReportOption(string Key, string Label);

    private static readonly ReportOption[] ReportOptions =
    [
        new("monthly", "التقرير الشهري والهامش الربحي"),
        new("top-items", "أفضل الأصناف مبيعاً وربحية"),
        new("users", "أداء المستخدمين والكاشير"),
        new("customers", "ملخص العملاء والفواتير"),
        new("discrepancies", "فروق أرصدة المخزون والصلاحيات"),
        new("expiring", "أصناف منتهية أو قريبة الانتهاء")
    ];

    public MainForm(ApiClientService apiClient)
    {
        InitializeComponent();
        _api = apiClient ?? throw new ArgumentNullException(nameof(apiClient));

        InitializeReportSelector();
        InitializeSessionDefaults();

        lblGridStatus.ForeColor = Color.FromArgb(23, 111, 166);
        lblGridStatus.Text = "اضغط على \"تحديث البيانات\" لمزامنة الأصناف والأرصدة.";
    }

    private void InitializeReportSelector()
    {
        cmbReportType.DisplayMember = nameof(ReportOption.Label);
        cmbReportType.ValueMember = nameof(ReportOption.Key);
        cmbReportType.DataSource = ReportOptions;
        cmbReportType.SelectedIndex = 0;
    }

    private void InitializeSessionDefaults()
    {
        var session = _api.Session;
        if (session is not null)
        {
            lblSessionInfo.Text = $"المستخدم: {session.UserCode} | المجموعة: {session.UserGroup} | الفرع: {session.BranchCode} | المخزن: {session.StoreCode ?? "-"}";
            txtBranchCode.Text = session.BranchCode;
            txtStoreCode.Text = session.StoreCode ?? string.Empty;
            txtTxBranch.Text = session.BranchCode;
            txtTxStore.Text = session.StoreCode ?? string.Empty;
            txtShiftBranch.Text = session.BranchCode;
            txtShiftCashier.Text = session.UserCode;
        }
    }

    private static bool IsTimeoutError(Exception ex)
    {
        return ex is TaskCanceledException ||
               ex.Message.Contains("Timeout", StringComparison.OrdinalIgnoreCase) ||
               ex.Message.Contains("Execution Timeout", StringComparison.OrdinalIgnoreCase) ||
               ex.Message.Contains("timed out", StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<T> ExecuteWithTimeoutRetryAsync<T>(
        Func<Task<T>> action,
        Action<string>? onRetryMessage = null,
        int maxRetries = 1)
    {
        var attempt = 0;
        while (true)
        {
            try
            {
                return await action();
            }
            catch (Exception ex) when (attempt < maxRetries && IsTimeoutError(ex))
            {
                attempt++;
                onRetryMessage?.Invoke("استغرق الاستعلام وقتاً أطول من المعتاد، جاري إعادة المحاولة...");
                await Task.Delay(2000);
            }
        }
    }

    private async Task RefreshCatalogAndStockAsync()
    {
        if (_isRefreshing)
            return;

        _isRefreshing = true;
        try
        {
            await LoadItemsInternalAsync();
            if (!string.IsNullOrWhiteSpace(txtBranchCode.Text) && !string.IsNullOrWhiteSpace(txtStoreCode.Text))
            {
                await LoadStockInternalAsync();
            }
            else
            {
                grpStock.Text = "أرصدة المخزون (لم يتم الجلب: أدخل الفرع والمخزن)";
            }
        }
        finally
        {
            _isRefreshing = false;
        }
    }

    private async Task LoadItemsInternalAsync()
    {
        btnLoadItems.Enabled = false;
        btnRefreshAll.Enabled = false;
        try
        {
            lblGridStatus.ForeColor = Color.FromArgb(23, 111, 166);
            lblGridStatus.Text = "جاري مزامنة كتالوج الأصناف مع قاعدة البيانات...";

            var items = await ExecuteWithTimeoutRetryAsync(
                () => _api.GetItemsAsync(txtSearch.Text, page: 1, pageSize: 50),
                msg => lblGridStatus.Text = msg);

            dgvItems.DataSource = items;
            FormatItemsGrid(dgvItems);
            grpItems.Text = $"كتالوج الأصناف ({items.Count} صنف)";

            lblGridStatus.ForeColor = Color.DarkGreen;
            lblGridStatus.Text = $"تم تحميل {items.Count} صنف من قاعدة البيانات.";
        }
        catch (Exception ex)
        {
            grpItems.Text = "كتالوج الأصناف (تعذر التحميل)";
            lblGridStatus.ForeColor = Color.Firebrick;
            lblGridStatus.Text = $"تعذر تحميل الأصناف: {ex.Message}";
        }
        finally
        {
            btnLoadItems.Enabled = true;
            btnRefreshAll.Enabled = true;
        }
    }

    private async Task LoadStockInternalAsync()
    {
        var branch = txtBranchCode.Text.Trim();
        var store = txtStoreCode.Text.Trim();

        if (string.IsNullOrWhiteSpace(branch) || string.IsNullOrWhiteSpace(store))
        {
            grpStock.Text = "أرصدة المخزون (يلزم إدخال كود الفرع وكود المخزن)";
            lblGridStatus.ForeColor = Color.Firebrick;
            lblGridStatus.Text = "لم يتم تحميل أرصدة المخزون: يرجى إدخال كود الفرع وكود المخزن.";
            return;
        }

        btnLoadStock.Enabled = false;
        btnRefreshAll.Enabled = false;
        try
        {
            lblGridStatus.ForeColor = Color.FromArgb(23, 111, 166);
            lblGridStatus.Text = $"جاري مزامنة أرصدة المخزون للفرع {branch} والمخزن {store}...";

            var balances = await ExecuteWithTimeoutRetryAsync(
                () => _api.GetStockBalancesAsync(branch, store),
                msg =>
                {
                    lblGridStatus.ForeColor = Color.FromArgb(23, 111, 166);
                    lblGridStatus.Text = msg;
                });

            dgvStock.SuspendLayout();
            dgvStock.DataSource = balances;
            FormatStockGrid(dgvStock);
            dgvStock.ResumeLayout();

            if (balances.Count == 0)
            {
                grpStock.Text = $"أرصدة المخزون (0 سجل للفرع {branch} والمخزن {store})";
                lblGridStatus.ForeColor = Color.DarkGoldenrod;
                lblGridStatus.Text = $"لا توجد سجلات رصيد في قاعدة البيانات للفرع ({branch}) والمخزن ({store}). تحقق من كود الفرع/المخزن أو بيانات المخزون.";
            }
            else
            {
                grpStock.Text = $"أرصدة المخزون ({balances.Count} سجل)";
                lblGridStatus.ForeColor = Color.DarkGreen;
                lblGridStatus.Text = $"تم تحميل {balances.Count} سجل رصيد للفرع {branch} والمخزن {store}.";
            }
        }
        catch (Exception ex)
        {
            dgvStock.DataSource = null;
            grpStock.Text = "أرصدة المخزون (فشل التحميل)";
            lblGridStatus.ForeColor = Color.Firebrick;
            lblGridStatus.Text = $"فشل تحميل أرصدة المخزون للفرع ({branch}) والمخزن ({store}): {ex.Message}";
        }
        finally
        {
            btnLoadStock.Enabled = true;
            btnRefreshAll.Enabled = true;
        }
    }

    private async void BtnRefreshAll_Click(object? sender, EventArgs e)
    {
        await RefreshCatalogAndStockAsync();
    }

    private async void BtnLoadItems_Click(object? sender, EventArgs e)
    {
        await LoadItemsInternalAsync();
    }

    private async void BtnLoadStock_Click(object? sender, EventArgs e)
    {
        await LoadStockInternalAsync();
    }

    private async void BtnClearFilters_Click(object? sender, EventArgs e)
    {
        txtSearch.Clear();
        InitializeSessionDefaults();
        await RefreshCatalogAndStockAsync();
    }

    private void BtnSendToTx_Click(object? sender, EventArgs e)
    {
        if (dgvItems.CurrentRow?.DataBoundItem is not ItemCatalogDto item)
        {
            MessageBox.Show("يرجى اختيار صنف من جدول الأصناف أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        ApplyItemToTransaction(item);
        tabMain.SelectedTab = tabStockTx;
    }

    private void DgvItems_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvItems.Rows[e.RowIndex].DataBoundItem is not ItemCatalogDto item)
            return;

        ApplyItemToTransaction(item);
    }

    private void ApplyItemToTransaction(ItemCatalogDto item)
    {
        txtTxItemCode.Text = item.ItemCode;
        numTxUnitPrice.Value = ClampToNumeric(item.CostPrice, numTxUnitPrice);
        numTxSalePrice.Value = ClampToNumeric(item.SalePriceWithTax > 0 ? item.SalePriceWithTax : item.SalePrice, numTxSalePrice);
    }

    private void ChkTxHasExpiry_CheckedChanged(object? sender, EventArgs e)
    {
        dtpTxExpiry.Enabled = chkTxHasExpiry.Checked;
    }

    private void BtnNewTx_Click(object? sender, EventArgs e)
    {
        txtTxItemCode.Clear();
        numTxQtyDelta.Value = 0;
        numTxUnitPrice.Value = 0;
        numTxSalePrice.Value = 0;
        chkTxHasExpiry.Checked = false;
        lblTxResult.Text = string.Empty;
    }

    private async void BtnPostTx_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTxBranch.Text) ||
            string.IsNullOrWhiteSpace(txtTxStore.Text) ||
            string.IsNullOrWhiteSpace(txtTxItemCode.Text) ||
            string.IsNullOrWhiteSpace(txtTxDocCode.Text))
        {
            lblTxResult.ForeColor = Color.Firebrick;
            lblTxResult.Text = "يرجى استكمال حقول الفرع والمخزن والمستند وكود الصنف.";
            return;
        }

        var request = new PostStockLineRequest(
            BranchCode: txtTxBranch.Text.Trim(),
            DocCode: txtTxDocCode.Text.Trim(),
            DocNumber: numTxDocNumber.Value,
            DocDate: dtpTxDocDate.Value.Date,
            StoreCode: txtTxStore.Text.Trim(),
            ItemCode: txtTxItemCode.Text.Trim(),
            QtyDelta: numTxQtyDelta.Value,
            UnitPrice: numTxUnitPrice.Value,
            SalePrice: numTxSalePrice.Value,
            ItemExpiryDate: chkTxHasExpiry.Checked ? dtpTxExpiry.Value.Date : null
        );

        btnPostTx.Enabled = false;
        btnNewTx.Enabled = false;
        try
        {
            lblTxResult.ForeColor = Color.FromArgb(23, 111, 166);
            lblTxResult.Text = "جاري ترحيل الحركة وتحديث الرصيد في قاعدة البيانات...";

            var result = await _api.PostStockTransactionAsync(request);
            lblTxResult.ForeColor = Color.DarkGreen;
            lblTxResult.Text = $"تم الترحيل بنجاح: {result}";

            txtBranchCode.Text = request.BranchCode;
            txtStoreCode.Text = request.StoreCode;
            await LoadStockInternalAsync();
        }
        catch (Exception ex)
        {
            lblTxResult.ForeColor = Color.Firebrick;
            lblTxResult.Text = ex.Message;
        }
        finally
        {
            btnPostTx.Enabled = true;
            btnNewTx.Enabled = true;
        }
    }

    private void BtnCalcNet_Click(object? sender, EventArgs e)
    {
        var net = numShiftSales.Value - numShiftReturns.Value;
        lblShiftNetValue.Text = $"الصافي: {net:N2}";
    }

    private void BtnResetShift_Click(object? sender, EventArgs e)
    {
        numShiftCashInHand.Value = 0;
        numShiftSales.Value = 0;
        numShiftReturns.Value = 0;
        lblShiftNetValue.Text = "الصافي: 0.00";
        lblShiftResult.Text = string.Empty;
    }

    private static string NormalizePaymentType(string? rawPaymentType)
    {
        var trimmed = (rawPaymentType ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(trimmed))
            return "CA";

        return trimmed.Length > 2 ? trimmed[..2] : trimmed;
    }

    private async void BtnCloseShift_Click(object? sender, EventArgs e)
    {
        var branchCode = txtShiftBranch.Text.Trim();
        var cashierCode = txtShiftCashier.Text.Trim();

        if (string.IsNullOrWhiteSpace(branchCode) ||
            string.IsNullOrWhiteSpace(cashierCode))
        {
            lblShiftResult.ForeColor = Color.Firebrick;
            lblShiftResult.Text = "يرجى إدخال كود الفرع وكود الكاشير.";
            return;
        }

        var confirm = MessageBox.Show(
            $"تأكيد إقفال الوردية للفرع ({branchCode}) والكاشير ({cashierCode})؟",
            "تأكيد إقفال الوردية",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
            return;

        BtnCalcNet_Click(sender, e);

        var paymentType = NormalizePaymentType(txtShiftPayType.Text);
        txtShiftPayType.Text = paymentType;

        var request = new CloseShiftRequest(
            BranchCode: branchCode,
            CashierCode: cashierCode,
            PaymentType: paymentType,
            TransTime: DateTime.Now,
            MoneyValue1: numShiftSales.Value,
            MoneyValue2: numShiftReturns.Value,
            UpToSalesDocNumber: 0m,
            UserCashInHand: numShiftCashInHand.Value,
            MoneyValueSales: numShiftSales.Value,
            MoneyValueRet: numShiftReturns.Value,
            Currency: 1,
            RateAvg: 1m,
            BankCode: string.Empty
        );

        btnCloseShift.Enabled = false;
        btnResetShift.Enabled = false;
        try
        {
            lblShiftResult.ForeColor = Color.FromArgb(23, 111, 166);
            lblShiftResult.Text = "جاري إقفال الوردية وحفظ التسوية...";

            await _api.CloseShiftAsync(request);
            lblShiftResult.ForeColor = Color.DarkGreen;
            lblShiftResult.Text = "تم إقفال الوردية بنجاح.";
        }
        catch (Exception ex)
        {
            lblShiftResult.ForeColor = Color.Firebrick;
            lblShiftResult.Text = ex.Message.Contains("truncated", StringComparison.OrdinalIgnoreCase)
                ? $"{ex.Message} (تحقق من أطوال حقول الفرع/الكاشير/نوع الدفع في قاعدة البيانات)"
                : ex.Message;
        }
        finally
        {
            btnCloseShift.Enabled = true;
            btnResetShift.Enabled = true;
        }
    }

    private async void BtnLoadReport_Click(object? sender, EventArgs e)
    {
        var key = (cmbReportType.SelectedValue as string) ?? "monthly";
        var top = (int)numReportTop.Value;
        var daysAhead = (int)numExpiryDays.Value;

        btnLoadReport.Enabled = false;
        UseWaitCursor = true;
        try
        {
            lblReportStatus.ForeColor = Color.FromArgb(23, 111, 166);
            lblReportStatus.Text = "جاري تحميل بيانات التقرير من الخادم...";

            Action<string> onRetry = msg =>
            {
                lblReportStatus.ForeColor = Color.FromArgb(23, 111, 166);
                lblReportStatus.Text = msg;
            };

            switch (key)
            {
                case "monthly":
                {
                    var rows = await ExecuteWithTimeoutRetryAsync(() => _api.GetMonthlyOverviewAsync(), onRetry);
                    dgvReport.DataSource = rows;
                    FormatMonthlyReportGrid(dgvReport);
                    lblReportStatus.ForeColor = Color.DarkGreen;
                    lblReportStatus.Text = $"تم تحميل {rows.Count} شهراً من التقرير الشهري والهامش الربحي.";
                    break;
                }
                case "top-items":
                {
                    var rows = await ExecuteWithTimeoutRetryAsync(() => _api.GetTopItemsAsync(top), onRetry);
                    dgvReport.DataSource = rows;
                    FormatTopItemsGrid(dgvReport);
                    lblReportStatus.ForeColor = Color.DarkGreen;
                    lblReportStatus.Text = $"تم تحميل أفضل {rows.Count} صنفاً.";
                    break;
                }
                case "users":
                {
                    var rows = await ExecuteWithTimeoutRetryAsync(() => _api.GetUsersPerformanceAsync(), onRetry);
                    dgvReport.DataSource = rows;
                    FormatUsersPerformanceGrid(dgvReport);
                    lblReportStatus.ForeColor = Color.DarkGreen;
                    lblReportStatus.Text = $"تم تحميل أداء {rows.Count} مستخدماً.";
                    break;
                }
                case "customers":
                {
                    var rows = await ExecuteWithTimeoutRetryAsync(() => _api.GetCustomersSummaryAsync(top), onRetry);
                    dgvReport.DataSource = rows;
                    FormatCustomersGrid(dgvReport);
                    lblReportStatus.ForeColor = Color.DarkGreen;
                    lblReportStatus.Text = $"تم تحميل بيانات {rows.Count} عميلاً.";
                    break;
                }
                case "discrepancies":
                {
                    var rows = await ExecuteWithTimeoutRetryAsync(() => _api.GetStockDiscrepanciesAsync(top), onRetry);
                    dgvReport.DataSource = rows;
                    FormatDiscrepanciesGrid(dgvReport);
                    lblReportStatus.ForeColor = Color.DarkGreen;
                    lblReportStatus.Text = $"تم تحميل {rows.Count} صنفاً بفروق أرصدة.";
                    break;
                }
                case "expiring":
                {
                    var rows = await ExecuteWithTimeoutRetryAsync(() => _api.GetExpiringStockAsync(daysAhead, top), onRetry);
                    dgvReport.DataSource = rows;
                    FormatExpiringGrid(dgvReport);
                    lblReportStatus.ForeColor = Color.DarkGreen;
                    lblReportStatus.Text = $"تم تحميل {rows.Count} صنفاً منتهياً أو قريب الانتهاء خلال {daysAhead} يوماً.";
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            dgvReport.DataSource = null;
            lblReportStatus.ForeColor = Color.Firebrick;
            lblReportStatus.Text = $"خطأ في تحميل التقرير: {ex.Message}";
        }
        finally
        {
            btnLoadReport.Enabled = true;
            UseWaitCursor = false;
        }
    }

    private static void FormatItemsGrid(DataGridView grid)
    {
        SetColumnHeader(grid, nameof(ItemCatalogDto.ItemCode), "كود الصنف");
        SetColumnHeader(grid, nameof(ItemCatalogDto.ItemName), "اسم الصنف");
        SetColumnHeader(grid, nameof(ItemCatalogDto.ScientificName), "الاسم العلمي");
        SetColumnHeader(grid, nameof(ItemCatalogDto.PrimaryBarcode), "الباركود");
        SetColumnHeader(grid, nameof(ItemCatalogDto.UnitName), "الوحدة");
        SetColumnHeader(grid, nameof(ItemCatalogDto.ClassifNameAr), "التصنيف");
        SetColumnHeader(grid, nameof(ItemCatalogDto.CostPrice), "سعر التكلفة", "N2");
        SetColumnHeader(grid, nameof(ItemCatalogDto.SalePrice), "سعر البيع", "N2");
        SetColumnHeader(grid, nameof(ItemCatalogDto.SalePriceWithTax), "سعر البيع بالضريبة", "N2");
        SetColumnHeader(grid, nameof(ItemCatalogDto.TaxPercent), "نسبة الضريبة %", "N2");
        SetColumnHeader(grid, nameof(ItemCatalogDto.LastUpdate), "آخر تحديث", "yyyy-MM-dd");

        HideColumn(grid, nameof(ItemCatalogDto.UnitCode));
        HideColumn(grid, nameof(ItemCatalogDto.ClassifCode));
        HideColumn(grid, nameof(ItemCatalogDto.ItemExpiry));
        HideColumn(grid, nameof(ItemCatalogDto.ItemNoMoreUse));
        HideColumn(grid, nameof(ItemCatalogDto.ItemArchive));
    }

    private static void FormatStockGrid(DataGridView grid)
    {
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

        SetColumnHeader(grid, nameof(StockBalanceDto.ItemCode), "كود الصنف");
        SetColumnHeader(grid, nameof(StockBalanceDto.ItemName), "اسم الصنف");
        SetColumnHeader(grid, nameof(StockBalanceDto.BranchCode), "كود الفرع");
        SetColumnHeader(grid, nameof(StockBalanceDto.BranchName), "اسم الفرع");
        SetColumnHeader(grid, nameof(StockBalanceDto.StoreCode), "كود المخزن");
        SetColumnHeader(grid, nameof(StockBalanceDto.StoreName), "اسم المخزن");
        SetColumnHeader(grid, nameof(StockBalanceDto.NowQty), "الرصيد الحالي", "N2");
        SetColumnHeader(grid, nameof(StockBalanceDto.NowCostPrice), "متوسط التكلفة", "N2");
        SetColumnHeader(grid, nameof(StockBalanceDto.SalePrice), "سعر البيع", "N2");
        SetColumnHeader(grid, nameof(StockBalanceDto.SalePriceWithTax), "سعر البيع بالضريبة", "N2");
        SetColumnHeader(grid, nameof(StockBalanceDto.ModifLastUpdate), "آخر تعديل", "yyyy-MM-dd");

        HideColumn(grid, nameof(StockBalanceDto.ItemExpiry));
    }

    private static void FormatMonthlyReportGrid(DataGridView grid)
    {
        SetColumnHeader(grid, nameof(MonthlyOverviewDto.YearMonth), "الشهر");
        SetColumnHeader(grid, nameof(MonthlyOverviewDto.SalesInvoicesCount), "فواتير البيع", "N0");
        SetColumnHeader(grid, nameof(MonthlyOverviewDto.TotalSalesValue), "إجمالي المبيعات", "N2");
        SetColumnHeader(grid, nameof(MonthlyOverviewDto.ItemMasterCostTotal), "تكلفة الأصناف", "N2");
        SetColumnHeader(grid, nameof(MonthlyOverviewDto.GrossMarginFromItemCost), "هامش الربح", "N2");
        SetColumnHeader(grid, nameof(MonthlyOverviewDto.CustomerReturnsValue), "مرتجع العملاء", "N2");
        SetColumnHeader(grid, nameof(MonthlyOverviewDto.PurchaseInvoicesCount), "فواتير الشراء", "N0");
        SetColumnHeader(grid, nameof(MonthlyOverviewDto.TotalPurchasesValue), "إجمالي المشتريات", "N2");
        SetColumnHeader(grid, nameof(MonthlyOverviewDto.SupplierReturnsValue), "مرتجع الموردين", "N2");
        SetColumnHeader(grid, nameof(MonthlyOverviewDto.InventorySurplusValue), "فائض الجرد", "N2");
        SetColumnHeader(grid, nameof(MonthlyOverviewDto.InventoryShortageValue), "عجز الجرد", "N2");
    }

    private static void FormatTopItemsGrid(DataGridView grid)
    {
        SetColumnHeader(grid, nameof(TopItemReportDto.ItemCode), "كود الصنف");
        SetColumnHeader(grid, nameof(TopItemReportDto.ItemName), "اسم الصنف");
        SetColumnHeader(grid, nameof(TopItemReportDto.MainBarcode), "الباركود الرئيسي");
        SetColumnHeader(grid, nameof(TopItemReportDto.InvoicesCount), "عدد الفواتير", "N0");
        SetColumnHeader(grid, nameof(TopItemReportDto.TotalSoldQty), "الكمية المباعة", "N2");
        SetColumnHeader(grid, nameof(TopItemReportDto.TotalSalesValue), "إجمالي المبيعات", "N2");
        SetColumnHeader(grid, nameof(TopItemReportDto.TotalCostValue), "إجمالي التكلفة", "N2");
        SetColumnHeader(grid, nameof(TopItemReportDto.GrossProfit), "مجمل الربح", "N2");
        SetColumnHeader(grid, nameof(TopItemReportDto.CurrentStockQty), "الرصيد الحالي", "N2");
    }

    private static void FormatUsersPerformanceGrid(DataGridView grid)
    {
        SetColumnHeader(grid, nameof(UserPerformanceDto.UserCode), "كود المستخدم");
        SetColumnHeader(grid, nameof(UserPerformanceDto.UserId), "اسم المستخدم");
        SetColumnHeader(grid, nameof(UserPerformanceDto.UserGroup), "المجموعة");
        SetColumnHeader(grid, nameof(UserPerformanceDto.SalesInvoicesCount), "فواتير البيع", "N0");
        SetColumnHeader(grid, nameof(UserPerformanceDto.TotalSalesValue), "قيمة المبيعات", "N2");
        SetColumnHeader(grid, nameof(UserPerformanceDto.CustomerReturnsCount), "عدد المرتجعات", "N0");
        SetColumnHeader(grid, nameof(UserPerformanceDto.CustomerReturnsValue), "قيمة المرتجعات", "N2");
        SetColumnHeader(grid, nameof(UserPerformanceDto.PurchaseInvoicesCount), "فواتير الشراء", "N0");
        SetColumnHeader(grid, nameof(UserPerformanceDto.TotalPurchasesValue), "قيمة المشتريات", "N2");
        SetColumnHeader(grid, nameof(UserPerformanceDto.LastActivityTime), "آخر نشاط", "yyyy-MM-dd HH:mm");
    }

    private static void FormatCustomersGrid(DataGridView grid)
    {
        SetColumnHeader(grid, nameof(CustomerSummaryDto.BranchCustCode), "كود العميل");
        SetColumnHeader(grid, nameof(CustomerSummaryDto.BranchCustName), "اسم العميل");
        SetColumnHeader(grid, nameof(CustomerSummaryDto.MobileNo), "الجوال");
        SetColumnHeader(grid, nameof(CustomerSummaryDto.ZoneName), "المنطقة");
        SetColumnHeader(grid, nameof(CustomerSummaryDto.StreetName1), "العنوان");
        SetColumnHeader(grid, nameof(CustomerSummaryDto.InvoicesCount), "عدد الفواتير", "N0");
        SetColumnHeader(grid, nameof(CustomerSummaryDto.TotalInvoicesValue), "إجمالي الفواتير", "N2");
        SetColumnHeader(grid, nameof(CustomerSummaryDto.TotalPaidValue), "المدفوع", "N2");
        SetColumnHeader(grid, nameof(CustomerSummaryDto.LastOrderTime), "آخر طلب", "yyyy-MM-dd HH:mm");
    }

    private static void FormatDiscrepanciesGrid(DataGridView grid)
    {
        SetColumnHeader(grid, nameof(StockDiscrepancyDto.StoreCode), "المخزن");
        SetColumnHeader(grid, nameof(StockDiscrepancyDto.ItemCode), "كود الصنف");
        SetColumnHeader(grid, nameof(StockDiscrepancyDto.ItemName), "اسم الصنف");
        SetColumnHeader(grid, nameof(StockDiscrepancyDto.StkBalQty), "رصيد stkbal", "N2");
        SetColumnHeader(grid, nameof(StockDiscrepancyDto.StkBalExpiryQty), "رصيد الصلاحيات", "N2");
        SetColumnHeader(grid, nameof(StockDiscrepancyDto.QtyDiff), "الفرق", "N2");
    }

    private static void FormatExpiringGrid(DataGridView grid)
    {
        SetColumnHeader(grid, nameof(ExpiringStockDto.StoreCode), "المخزن");
        SetColumnHeader(grid, nameof(ExpiringStockDto.ItemCode), "كود الصنف");
        SetColumnHeader(grid, nameof(ExpiringStockDto.ItemName), "اسم الصنف");
        SetColumnHeader(grid, nameof(ExpiringStockDto.ItemExpiryDate), "تاريخ الانتهاء", "yyyy-MM-dd");
        SetColumnHeader(grid, nameof(ExpiringStockDto.ItemQty), "الكمية", "N2");
        SetColumnHeader(grid, nameof(ExpiringStockDto.UnitCost), "تكلفة الوحدة", "N2");
        SetColumnHeader(grid, nameof(ExpiringStockDto.TotalCostAtRisk), "تكلفة معرضة للخطر", "N2");
        SetColumnHeader(grid, nameof(ExpiringStockDto.DaysToExpiry), "الأيام المتبقية", "N0");
    }

    private static void SetColumnHeader(DataGridView grid, string columnName, string headerText, string? format = null)
    {
        if (!grid.Columns.Contains(columnName) || grid.Columns[columnName] is not { } col)
            return;

        col.HeaderText = headerText;

        if (!string.IsNullOrWhiteSpace(format))
        {
            col.DefaultCellStyle.Format = format;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }

    private static void HideColumn(DataGridView grid, string columnName)
    {
        if (grid.Columns.Contains(columnName) && grid.Columns[columnName] is { } col)
        {
            col.Visible = false;
        }
    }

    private static decimal ClampToNumeric(decimal value, NumericUpDown control)
    {
        if (value < control.Minimum) return control.Minimum;
        if (value > control.Maximum) return control.Maximum;
        return value;
    }
}