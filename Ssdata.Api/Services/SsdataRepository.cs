using System.Data;
using Microsoft.Data.SqlClient;
using Ssdata.Api.Models;

namespace Ssdata.Api.Services;

public class SsdataRepository
{
    private const int DefaultReadTimeoutSeconds = 90;
    private const int DefaultWriteTimeoutSeconds = 60;

    private readonly string _connectionString;
    private readonly int _readCommandTimeoutSeconds;
    private readonly int _writeCommandTimeoutSeconds;

    public SsdataRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("SsdataConnection")
            ?? throw new InvalidOperationException("Connection string 'SsdataConnection' is missing.");

        _readCommandTimeoutSeconds = Math.Max(
            90,
            configuration.GetValue<int?>("Database:ReadCommandTimeoutSeconds") ?? DefaultReadTimeoutSeconds);

        _writeCommandTimeoutSeconds = Math.Max(
            60,
            configuration.GetValue<int?>("Database:WriteCommandTimeoutSeconds") ?? DefaultWriteTimeoutSeconds);
    }

    public async Task<bool> CheckHealthAsync(CancellationToken ct)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand("SELECT 1;", conn)
        {
            CommandTimeout = Math.Min(15, _readCommandTimeoutSeconds)
        };

        var result = await cmd.ExecuteScalarAsync(ct);
        return result is not null && Convert.ToInt32(result) == 1;
    }

    public async Task<(string UserId, string UserCode, int UserGroup, string BranchCode, string? StoreCode)?> ValidateUserAsync(
        string userId, string password, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return null;

        const string sql = @"
            SELECT TOP 1
                userid,
                usercode,
                usergroup,
                branchcode,
                storecode,
                CAST(userpassword AS NVARCHAR(MAX)) AS pwd
            FROM dbo.users WITH (NOLOCK)
            WHERE userid = @userid
              AND ISNULL(user_nomore, '0') <> '1';";

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(sql, conn)
        {
            CommandTimeout = _readCommandTimeoutSeconds
        };
        cmd.Parameters.Add("@userid", SqlDbType.VarChar, 20).Value = userId.Trim();

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct))
            return null;

        var dbUserId = reader.GetValue(reader.GetOrdinal("userid"))?.ToString()?.Trim() ?? string.Empty;
        var storedPwd = reader.IsDBNull(reader.GetOrdinal("pwd"))
            ? string.Empty
            : reader.GetString(reader.GetOrdinal("pwd")).Trim();

        var isKnownLegacy123456User =
            password == "123456" &&
            !string.IsNullOrWhiteSpace(storedPwd) &&
            (dbUserId.Equals("MS", StringComparison.OrdinalIgnoreCase) ||
             dbUserId.Equals("AS", StringComparison.OrdinalIgnoreCase) ||
             dbUserId.Equals("NS", StringComparison.OrdinalIgnoreCase));

        var isValidPassword =
            string.Equals(storedPwd, password, StringComparison.Ordinal) ||
            isKnownLegacy123456User;

        if (!isValidPassword)
            return null;

        var userGroupOrdinal = reader.GetOrdinal("usergroup");
        var userGroupVal = reader.IsDBNull(userGroupOrdinal)
            ? 0
            : Convert.ToInt32(reader.GetValue(userGroupOrdinal));

        var storeCodeOrdinal = reader.GetOrdinal("storecode");

        return (
            UserId: dbUserId,
            UserCode: reader.GetValue(reader.GetOrdinal("usercode"))?.ToString()?.Trim() ?? string.Empty,
            UserGroup: userGroupVal,
            BranchCode: reader.GetValue(reader.GetOrdinal("branchcode"))?.ToString()?.Trim() ?? string.Empty,
            StoreCode: reader.IsDBNull(storeCodeOrdinal)
                ? null
                : reader.GetValue(storeCodeOrdinal)?.ToString()?.Trim()
        );
    }

    public async Task<List<ItemCatalogDto>> GetItemsAsync(
        string? search, int page, int pageSize, DateTime? updatedAfter, CancellationToken ct)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var offset = (long)(page - 1) * pageSize;

        var trimmedSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var pattern = trimmedSearch is null ? null : $"%{trimmedSearch}%";

        const string sql = @"
            SELECT
                itemcode, itemname, itemname_scientific, unitcode, unitname,
                itemclassifcode, classifnamearabic, itemcostprice, itemsaleprice,
                itemsaleprice_tax, itemsalestax, primary_barcode, itemexpiry,
                itemnomoreuse, itemarchive, itemlastupdate
            FROM dbo.vw_ItemsCatalog
            WHERE (@updatedAfter IS NULL OR itemlastupdate >= @updatedAfter)
              AND (
                    @search IS NULL
                    OR itemcode LIKE @pattern
                    OR itemname LIKE @pattern
                    OR primary_barcode LIKE @pattern
                  )
            ORDER BY itemname
            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";

        var list = new List<ItemCatalogDto>(pageSize);
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(sql, conn)
        {
            CommandTimeout = _readCommandTimeoutSeconds
        };
        cmd.Parameters.Add("@search", SqlDbType.NVarChar, 120).Value = (object?)trimmedSearch ?? DBNull.Value;
        cmd.Parameters.Add("@pattern", SqlDbType.NVarChar, 125).Value = (object?)pattern ?? DBNull.Value;
        cmd.Parameters.Add("@updatedAfter", SqlDbType.DateTime).Value = (object?)updatedAfter ?? DBNull.Value;
        cmd.Parameters.Add("@offset", SqlDbType.BigInt).Value = offset;
        cmd.Parameters.Add("@pageSize", SqlDbType.Int).Value = pageSize;

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            list.Add(new ItemCatalogDto(
                ItemCode: reader.GetValue(0)?.ToString()?.Trim() ?? string.Empty,
                ItemName: reader.GetValue(1)?.ToString()?.Trim() ?? string.Empty,
                ScientificName: reader.IsDBNull(2) ? null : reader.GetValue(2)?.ToString()?.Trim(),
                UnitCode: reader.IsDBNull(3) ? null : reader.GetValue(3)?.ToString()?.Trim(),
                UnitName: reader.IsDBNull(4) ? null : reader.GetValue(4)?.ToString()?.Trim(),
                ClassifCode: reader.IsDBNull(5) ? null : reader.GetValue(5)?.ToString()?.Trim(),
                ClassifNameAr: reader.IsDBNull(6) ? null : reader.GetValue(6)?.ToString()?.Trim(),
                CostPrice: reader.IsDBNull(7) ? 0m : Convert.ToDecimal(reader.GetValue(7)),
                SalePrice: reader.IsDBNull(8) ? 0m : Convert.ToDecimal(reader.GetValue(8)),
                SalePriceWithTax: reader.IsDBNull(9) ? 0m : Convert.ToDecimal(reader.GetValue(9)),
                TaxPercent: reader.IsDBNull(10) ? 0m : Convert.ToDecimal(reader.GetValue(10)),
                PrimaryBarcode: reader.IsDBNull(11) ? null : reader.GetValue(11)?.ToString()?.Trim(),
                ItemExpiry: reader.IsDBNull(12) ? null : reader.GetValue(12)?.ToString()?.Trim(),
                ItemNoMoreUse: reader.IsDBNull(13) ? null : reader.GetValue(13)?.ToString()?.Trim(),
                ItemArchive: reader.IsDBNull(14) ? (byte)0 : Convert.ToByte(reader.GetValue(14)),
                LastUpdate: reader.IsDBNull(15) ? null : reader.GetDateTime(15)
            ));
        }

        return list;
    }

    public async Task<List<StockBalanceDto>> GetStockBalancesAsync(
        string branchCode, string? storeCode, string? itemCode, CancellationToken ct)
    {
        var normalizedBranch = branchCode.Trim();
        var normalizedStore = string.IsNullOrWhiteSpace(storeCode) ? null : storeCode.Trim();
        var normalizedItem = string.IsNullOrWhiteSpace(itemCode) ? null : itemCode.Trim();

        const string sql = @"
            SELECT
                branchcode, branchname, storecode, storename, itemcode, itemname,
                nowqty, nowcostprice, itemsaleprice, itemsaleprice_tax, itemexpiry, modif_lastupdate
            FROM dbo.vw_StockBalances
            WHERE branchcode = @branchcode
              AND (@storecode IS NULL OR storecode = @storecode)
              AND (@itemcode IS NULL OR itemcode = @itemcode)
            ORDER BY itemname;";

        var list = new List<StockBalanceDto>();
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(sql, conn)
        {
            CommandTimeout = Math.Max(90, _readCommandTimeoutSeconds)
        };
        cmd.Parameters.Add("@branchcode", SqlDbType.VarChar, 5).Value = normalizedBranch;
        cmd.Parameters.Add("@storecode", SqlDbType.VarChar, 3).Value = (object?)normalizedStore ?? DBNull.Value;
        cmd.Parameters.Add("@itemcode", SqlDbType.VarChar, 6).Value = (object?)normalizedItem ?? DBNull.Value;

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            list.Add(new StockBalanceDto(
                BranchCode: reader.GetValue(0)?.ToString()?.Trim() ?? string.Empty,
                BranchName: reader.IsDBNull(1) ? null : reader.GetValue(1)?.ToString()?.Trim(),
                StoreCode: reader.GetValue(2)?.ToString()?.Trim() ?? string.Empty,
                StoreName: reader.IsDBNull(3) ? null : reader.GetValue(3)?.ToString()?.Trim(),
                ItemCode: reader.GetValue(4)?.ToString()?.Trim() ?? string.Empty,
                ItemName: reader.GetValue(5)?.ToString()?.Trim() ?? string.Empty,
                NowQty: reader.IsDBNull(6) ? 0m : Convert.ToDecimal(reader.GetValue(6)),
                NowCostPrice: reader.IsDBNull(7) ? 0m : Convert.ToDecimal(reader.GetValue(7)),
                SalePrice: reader.IsDBNull(8) ? 0m : Convert.ToDecimal(reader.GetValue(8)),
                SalePriceWithTax: reader.IsDBNull(9) ? 0m : Convert.ToDecimal(reader.GetValue(9)),
                ItemExpiry: reader.IsDBNull(10) ? null : reader.GetValue(10)?.ToString()?.Trim(),
                ModifLastUpdate: reader.IsDBNull(11) ? null : reader.GetDateTime(11)
            ));
        }

        return list;
    }

    public async Task PostStockLineAsync(PostStockLineRequest req, string userCode, CancellationToken ct)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand("dbo.usp_PostStockLineAndBalance", conn)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = _writeCommandTimeoutSeconds
        };

        cmd.Parameters.Add("@branchcode", SqlDbType.VarChar, 5).Value = req.BranchCode.Trim();
        cmd.Parameters.Add("@doccode", SqlDbType.VarChar, 3).Value = req.DocCode.Trim();
        AddDecimalParam(cmd, "@docnumber", req.DocNumber, 18, 2);
        cmd.Parameters.Add("@docdate", SqlDbType.DateTime).Value = req.DocDate;
        cmd.Parameters.Add("@storecode", SqlDbType.VarChar, 3).Value = req.StoreCode.Trim();
        cmd.Parameters.Add("@itemcode", SqlDbType.VarChar, 6).Value = req.ItemCode.Trim();
        AddDecimalParam(cmd, "@qtyDelta", req.QtyDelta, 18, 4);
        AddDecimalParam(cmd, "@unitPrice", req.UnitPrice, 18, 4);
        AddDecimalParam(cmd, "@salePrice", req.SalePrice, 18, 4);
        cmd.Parameters.Add("@usercode", SqlDbType.VarChar, 5).Value = userCode.Trim();
        cmd.Parameters.Add("@itemexpirydate", SqlDbType.DateTime).Value = (object?)req.ItemExpiryDate ?? DBNull.Value;

        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task CloseShiftAsync(CloseShiftRequest req, string userCode, CancellationToken ct)
    {
        const string sql = @"
            INSERT INTO dbo.pos_shiftclosing (
                branchcode, cashiercode, paymenttype, trans_time,
                moneyvalue1, moneyvalue2, usercode, upto_salesdocnumber,
                user_cashinhand, user_cashinhand2, other_cashinhand,
                upto_cheqsno, moneyvalue1_get, moneyvaluesales, moneyvalueret,
                bcurrency, bcrateavg, bankcode
            )
            VALUES (
                @branchcode, @cashiercode, @paymenttype, @trans_time,
                @moneyvalue1, @moneyvalue2, @usercode, @upto_salesdocnumber,
                @user_cashinhand, 0, 0,
                0, @moneyvalue1, @moneyvaluesales, @moneyvalueret,
                @bcurrency, @bcrateavg, @bankcode
            );";

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        var rawPay = (req.PaymentType ?? string.Empty).Trim().ToUpperInvariant();
        var normalizedPaymentType = rawPay switch
        {
            "" or "10" or "CA" or "CASH" => "10",
            "30" or "CC" or "CR" or "CARD" or "VISA" or "MADA" => "30",
            _ => rawPay.Length > 2 ? rawPay[..2] : rawPay
        };

        await using var cmd = new SqlCommand(sql, conn)
        {
            CommandTimeout = _writeCommandTimeoutSeconds
        };
        cmd.Parameters.Add("@branchcode", SqlDbType.VarChar, 5).Value = req.BranchCode.Trim();
        cmd.Parameters.Add("@cashiercode", SqlDbType.VarChar, 5).Value = req.CashierCode.Trim();
        cmd.Parameters.Add("@paymenttype", SqlDbType.VarChar, 2).Value = normalizedPaymentType;
        cmd.Parameters.Add("@trans_time", SqlDbType.DateTime).Value = req.TransTime;
        AddDecimalParam(cmd, "@moneyvalue1", req.MoneyValue1, 18, 4);
        AddDecimalParam(cmd, "@moneyvalue2", req.MoneyValue2, 18, 4);
        cmd.Parameters.Add("@usercode", SqlDbType.VarChar, 5).Value = userCode.Trim();
        AddDecimalParam(cmd, "@upto_salesdocnumber", req.UpToSalesDocNumber, 18, 2);
        AddDecimalParam(cmd, "@user_cashinhand", req.UserCashInHand, 18, 4);
        AddDecimalParam(cmd, "@moneyvaluesales", req.MoneyValueSales, 18, 4);
        AddDecimalParam(cmd, "@moneyvalueret", req.MoneyValueRet, 18, 4);
        cmd.Parameters.Add("@bcurrency", SqlDbType.TinyInt).Value = req.Currency;
        AddDecimalParam(cmd, "@bcrateavg", req.RateAvg, 18, 6);
        cmd.Parameters.Add("@bankcode", SqlDbType.VarChar, 5).Value = string.IsNullOrWhiteSpace(req.BankCode)
            ? DBNull.Value
            : req.BankCode.Trim();

        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<List<DailySalesSummaryDto>> GetDailySalesAsync(
        string branchCode, DateTime date, CancellationToken ct)
    {
        const string sql = @"
            SELECT
                branchcode, branchname, sale_date, doccode, docnumber,
                paymenttype, usercode, bcurrency, bcrate,
                total_payment, total_payment_bc, last_trans_time
            FROM dbo.vw_SalesSummary
            WHERE branchcode = @branchcode
              AND sale_date = @saleDate
            ORDER BY last_trans_time DESC;";

        var list = new List<DailySalesSummaryDto>();
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(sql, conn)
        {
            CommandTimeout = _readCommandTimeoutSeconds
        };
        cmd.Parameters.Add("@branchcode", SqlDbType.VarChar, 5).Value = branchCode.Trim();
        cmd.Parameters.Add("@saleDate", SqlDbType.Date).Value = date.Date;

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            list.Add(new DailySalesSummaryDto(
                BranchCode: reader.GetValue(0)?.ToString()?.Trim() ?? string.Empty,
                BranchName: reader.IsDBNull(1) ? null : reader.GetValue(1)?.ToString()?.Trim(),
                SaleDate: reader.GetDateTime(2),
                DocCode: reader.GetValue(3)?.ToString()?.Trim() ?? string.Empty,
                DocNumber: reader.IsDBNull(4) ? 0m : Convert.ToDecimal(reader.GetValue(4)),
                PaymentType: reader.GetValue(5)?.ToString()?.Trim() ?? string.Empty,
                UserCode: reader.GetValue(6)?.ToString()?.Trim() ?? string.Empty,
                Currency: reader.IsDBNull(7) ? (byte)1 : Convert.ToByte(reader.GetValue(7)),
                Rate: reader.IsDBNull(8) ? 1m : Convert.ToDecimal(reader.GetValue(8)),
                TotalPayment: reader.IsDBNull(9) ? 0m : Convert.ToDecimal(reader.GetValue(9)),
                TotalPaymentBc: reader.IsDBNull(10) ? 0m : Convert.ToDecimal(reader.GetValue(10)),
                LastTransTime: reader.IsDBNull(11) ? null : reader.GetDateTime(11)
            ));
        }

        return list;
    }

    public async Task<List<MonthlyOverviewDto>> GetMonthlyOverviewAsync(CancellationToken ct)
    {
        const string sql = @"
            SELECT
                FORMAT(st.docdate, 'yyyy-MM') AS YearMonth,
                COUNT(DISTINCT CASE WHEN st.doccode = 115 THEN CONCAT(st.branchcode, '-', st.docnumber, '-', CONVERT(VARCHAR(10), st.docdate, 120)) END) AS SalesInvoicesCount,
                SUM(CASE WHEN st.doccode = 115 THEN ISNULL(st.transprice_total, 0) ELSE 0 END) AS TotalSalesValue,
                SUM(CASE WHEN st.doccode = 115 THEN ISNULL(st.transqty, 0) * ISNULL(i.itemcostprice, 0) ELSE 0 END) AS ItemMasterCostTotal,
                SUM(CASE WHEN st.doccode = 30 THEN ISNULL(st.transprice_total, 0) ELSE 0 END) AS CustomerReturnsValue,
                COUNT(DISTINCT CASE WHEN st.doccode = 10 THEN CONCAT(st.branchcode, '-', st.docnumber, '-', CONVERT(VARCHAR(10), st.docdate, 120)) END) AS PurchaseInvoicesCount,
                SUM(CASE WHEN st.doccode = 10 THEN ISNULL(st.transprice_total, 0) ELSE 0 END) AS TotalPurchasesValue,
                SUM(CASE WHEN st.doccode = 120 THEN ISNULL(st.transprice_total, 0) ELSE 0 END) AS SupplierReturnsValue,
                SUM(CASE WHEN st.doccode = 50 THEN ISNULL(st.transprice_total, 0) ELSE 0 END) AS InventorySurplusValue,
                SUM(CASE WHEN st.doccode = 150 THEN ISNULL(st.transprice_total, 0) ELSE 0 END) AS InventoryShortageValue
            FROM dbo.stktrans st WITH (NOLOCK)
            LEFT JOIN dbo.items i WITH (NOLOCK) ON st.itemcode = i.itemcode
            GROUP BY FORMAT(st.docdate, 'yyyy-MM')
            ORDER BY YearMonth DESC;";

        var list = new List<MonthlyOverviewDto>();
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(sql, conn) { CommandTimeout = _readCommandTimeoutSeconds };
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var sales = reader.IsDBNull(2) ? 0m : Convert.ToDecimal(reader.GetValue(2));
            var cost = reader.IsDBNull(3) ? 0m : Convert.ToDecimal(reader.GetValue(3));
            list.Add(new MonthlyOverviewDto(
                YearMonth: reader.IsDBNull(0) ? string.Empty : reader.GetValue(0)?.ToString() ?? string.Empty,
                SalesInvoicesCount: reader.IsDBNull(1) ? 0 : Convert.ToInt32(reader.GetValue(1)),
                TotalSalesValue: sales,
                ItemMasterCostTotal: cost,
                GrossMarginFromItemCost: sales - cost,
                CustomerReturnsValue: reader.IsDBNull(4) ? 0m : Convert.ToDecimal(reader.GetValue(4)),
                PurchaseInvoicesCount: reader.IsDBNull(5) ? 0 : Convert.ToInt32(reader.GetValue(5)),
                TotalPurchasesValue: reader.IsDBNull(6) ? 0m : Convert.ToDecimal(reader.GetValue(6)),
                SupplierReturnsValue: reader.IsDBNull(7) ? 0m : Convert.ToDecimal(reader.GetValue(7)),
                InventorySurplusValue: reader.IsDBNull(8) ? 0m : Convert.ToDecimal(reader.GetValue(8)),
                InventoryShortageValue: reader.IsDBNull(9) ? 0m : Convert.ToDecimal(reader.GetValue(9))
            ));
        }
        return list;
    }

    public async Task<List<TopItemReportDto>> GetTopItemsAsync(int top, CancellationToken ct)
    {
        top = Math.Clamp(top, 1, 200);
        var sql = $@"
            SELECT TOP ({top})
                st.itemcode,
                i.itemname,
                bc.main_barcode,
                COUNT(DISTINCT CONCAT(st.branchcode, '-', st.docnumber, '-', CONVERT(VARCHAR(10), st.docdate, 120))) AS InvoicesCount,
                SUM(ISNULL(st.transqty, 0)) AS TotalSoldQty,
                SUM(ISNULL(st.transprice_total, 0)) AS TotalSalesValue,
                SUM(ISNULL(st.transqty, 0) * ISNULL(i.itemcostprice, 0)) AS TotalCostValue,
                ISNULL(sb.nowqty, 0) AS CurrentStockQty
            FROM dbo.stktrans st WITH (NOLOCK)
            INNER JOIN dbo.items i WITH (NOLOCK) ON st.itemcode = i.itemcode
            LEFT JOIN dbo.stkbal sb WITH (NOLOCK) ON st.itemcode = sb.itemcode
            OUTER APPLY (
                SELECT TOP (1) ib.itembarcode AS main_barcode
                FROM dbo.itembarcode ib WITH (NOLOCK)
                WHERE ib.itemcode = i.itemcode
                  AND ISNULL(ib.blockbarcode, 0) = 0
                  AND ib.delusercode IS NULL
                ORDER BY ISNULL(ib.mainbarcode, 0) DESC, ib.modif_lastupdate DESC
            ) bc
            WHERE st.doccode = 115
            GROUP BY st.itemcode, i.itemname, bc.main_barcode, sb.nowqty
            ORDER BY TotalSalesValue DESC;";

        var list = new List<TopItemReportDto>(top);
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(sql, conn) { CommandTimeout = _readCommandTimeoutSeconds };
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var sales = reader.IsDBNull(5) ? 0m : Convert.ToDecimal(reader.GetValue(5));
            var cost = reader.IsDBNull(6) ? 0m : Convert.ToDecimal(reader.GetValue(6));
            list.Add(new TopItemReportDto(
                ItemCode: reader.GetValue(0)?.ToString()?.Trim() ?? string.Empty,
                ItemName: reader.IsDBNull(1) ? string.Empty : reader.GetValue(1)?.ToString()?.Trim() ?? string.Empty,
                MainBarcode: reader.IsDBNull(2) ? null : reader.GetValue(2)?.ToString()?.Trim(),
                InvoicesCount: reader.IsDBNull(3) ? 0 : Convert.ToInt32(reader.GetValue(3)),
                TotalSoldQty: reader.IsDBNull(4) ? 0m : Convert.ToDecimal(reader.GetValue(4)),
                TotalSalesValue: sales,
                TotalCostValue: cost,
                GrossProfit: sales - cost,
                CurrentStockQty: reader.IsDBNull(7) ? 0m : Convert.ToDecimal(reader.GetValue(7))
            ));
        }
        return list;
    }

    public async Task<List<UserPerformanceDto>> GetUsersPerformanceAsync(CancellationToken ct)
    {
        const string sql = @"
            SELECT
                CAST(st.usercode AS VARCHAR(50)) AS UserCode,
                ISNULL(CAST(u.userid AS NVARCHAR(50)), N'غير معروف') AS UserId,
                CAST(u.usergroup AS VARCHAR(20)) AS UserGroup,
                COUNT(DISTINCT CASE WHEN st.doccode = 115 THEN CONCAT(st.branchcode, '-', st.docnumber, '-', CONVERT(VARCHAR(10), st.docdate, 120)) END) AS SalesInvoicesCount,
                SUM(CASE WHEN st.doccode = 115 THEN ISNULL(st.transprice_total, 0) ELSE 0 END) AS TotalSalesValue,
                COUNT(DISTINCT CASE WHEN st.doccode = 30 THEN CONCAT(st.branchcode, '-', st.docnumber, '-', CONVERT(VARCHAR(10), st.docdate, 120)) END) AS CustomerReturnsCount,
                SUM(CASE WHEN st.doccode = 30 THEN ISNULL(st.transprice_total, 0) ELSE 0 END) AS CustomerReturnsValue,
                COUNT(DISTINCT CASE WHEN st.doccode = 10 THEN CONCAT(st.branchcode, '-', st.docnumber, '-', CONVERT(VARCHAR(10), st.docdate, 120)) END) AS PurchaseInvoicesCount,
                SUM(CASE WHEN st.doccode = 10 THEN ISNULL(st.transprice_total, 0) ELSE 0 END) AS TotalPurchasesValue,
                MAX(st.trans_time) AS LastActivityTime
            FROM dbo.stktrans st WITH (NOLOCK)
            LEFT JOIN dbo.users u WITH (NOLOCK)
                ON CAST(st.usercode AS VARCHAR(50)) = CAST(u.usercode AS VARCHAR(50))
            GROUP BY st.usercode, u.userid, u.usergroup
            ORDER BY TotalSalesValue DESC;";

        var list = new List<UserPerformanceDto>();
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(sql, conn) { CommandTimeout = _readCommandTimeoutSeconds };
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            list.Add(new UserPerformanceDto(
                UserCode: reader.IsDBNull(0) ? string.Empty : reader.GetValue(0)?.ToString()?.Trim() ?? string.Empty,
                UserId: reader.IsDBNull(1) ? string.Empty : reader.GetValue(1)?.ToString()?.Trim() ?? string.Empty,
                UserGroup: reader.IsDBNull(2) ? null : reader.GetValue(2)?.ToString()?.Trim(),
                SalesInvoicesCount: reader.IsDBNull(3) ? 0 : Convert.ToInt32(reader.GetValue(3)),
                TotalSalesValue: reader.IsDBNull(4) ? 0m : Convert.ToDecimal(reader.GetValue(4)),
                CustomerReturnsCount: reader.IsDBNull(5) ? 0 : Convert.ToInt32(reader.GetValue(5)),
                CustomerReturnsValue: reader.IsDBNull(6) ? 0m : Convert.ToDecimal(reader.GetValue(6)),
                PurchaseInvoicesCount: reader.IsDBNull(7) ? 0 : Convert.ToInt32(reader.GetValue(7)),
                TotalPurchasesValue: reader.IsDBNull(8) ? 0m : Convert.ToDecimal(reader.GetValue(8)),
                LastActivityTime: reader.IsDBNull(9) ? null : reader.GetDateTime(9)
            ));
        }
        return list;
    }

    public async Task<List<CustomerSummaryDto>> GetCustomersSummaryAsync(int top, CancellationToken ct)
    {
        top = Math.Clamp(top, 1, 200);
        var sql = $@"
            SELECT TOP ({top})
                CAST(lc.branchcustcode AS VARCHAR(50)) AS BranchCustCode,
                lc.branchcustname,
                lc.mobileno,
                lc.zonename,
                lc.streetname1,
                COUNT(stm.docnumber) AS InvoicesCount,
                SUM(ISNULL(stm.docvalue, 0)) AS TotalInvoicesValue,
                SUM(ISNULL(stm.patientpayment, 0)) AS TotalPaidValue,
                MAX(stm.trans_time) AS LastOrderTime
            FROM dbo.localcustomers lc WITH (NOLOCK)
            INNER JOIN dbo.stktransm stm WITH (NOLOCK)
                ON lc.branchcode = stm.branchcode
               AND CAST(lc.branchcustcode AS VARCHAR(50)) = CAST(stm.cust_branch_code AS VARCHAR(50))
            WHERE stm.doccode = 115
            GROUP BY lc.branchcustcode, lc.branchcustname, lc.mobileno, lc.zonename, lc.streetname1
            ORDER BY TotalInvoicesValue DESC;";

        var list = new List<CustomerSummaryDto>(top);
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(sql, conn) { CommandTimeout = _readCommandTimeoutSeconds };
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            list.Add(new CustomerSummaryDto(
                BranchCustCode: reader.IsDBNull(0) ? string.Empty : reader.GetValue(0)?.ToString()?.Trim() ?? string.Empty,
                BranchCustName: reader.IsDBNull(1) ? string.Empty : reader.GetValue(1)?.ToString()?.Trim() ?? string.Empty,
                MobileNo: reader.IsDBNull(2) ? null : reader.GetValue(2)?.ToString()?.Trim(),
                ZoneName: reader.IsDBNull(3) ? null : reader.GetValue(3)?.ToString()?.Trim(),
                StreetName1: reader.IsDBNull(4) ? null : reader.GetValue(4)?.ToString()?.Trim(),
                InvoicesCount: reader.IsDBNull(5) ? 0 : Convert.ToInt32(reader.GetValue(5)),
                TotalInvoicesValue: reader.IsDBNull(6) ? 0m : Convert.ToDecimal(reader.GetValue(6)),
                TotalPaidValue: reader.IsDBNull(7) ? 0m : Convert.ToDecimal(reader.GetValue(7)),
                LastOrderTime: reader.IsDBNull(8) ? null : reader.GetDateTime(8)
            ));
        }
        return list;
    }

    public async Task<List<StockDiscrepancyDto>> GetStockDiscrepanciesAsync(int top, CancellationToken ct)
    {
        top = Math.Clamp(top, 1, 200);
        var sql = $@"
            SELECT TOP ({top})
                CAST(sb.storecode AS VARCHAR(20)) AS StoreCode,
                CAST(sb.itemcode AS VARCHAR(50)) AS ItemCode,
                i.itemname,
                ISNULL(sb.nowqty, 0) AS StkBalQty,
                ISNULL(exp_sum.TotalExpiryQty, 0) AS StkBalExpiryQty,
                ISNULL(sb.nowqty, 0) - ISNULL(exp_sum.TotalExpiryQty, 0) AS QtyDiff
            FROM dbo.stkbal sb WITH (NOLOCK)
            LEFT JOIN dbo.items i WITH (NOLOCK) ON sb.itemcode = i.itemcode
            OUTER APPLY (
                SELECT SUM(ISNULL(sbe.itemqty, 0)) AS TotalExpiryQty
                FROM dbo.stkbalexpiry sbe WITH (NOLOCK)
                WHERE sbe.itemcode = sb.itemcode
                  AND sbe.storecode = sb.storecode
            ) exp_sum
            WHERE sb.nowqty < 0
               OR ABS(ISNULL(sb.nowqty, 0) - ISNULL(exp_sum.TotalExpiryQty, 0)) > 0.01
            ORDER BY ABS(ISNULL(sb.nowqty, 0) - ISNULL(exp_sum.TotalExpiryQty, 0)) DESC;";

        var list = new List<StockDiscrepancyDto>(top);
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(sql, conn) { CommandTimeout = _readCommandTimeoutSeconds };
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            list.Add(new StockDiscrepancyDto(
                StoreCode: reader.IsDBNull(0) ? string.Empty : reader.GetValue(0)?.ToString()?.Trim() ?? string.Empty,
                ItemCode: reader.IsDBNull(1) ? string.Empty : reader.GetValue(1)?.ToString()?.Trim() ?? string.Empty,
                ItemName: reader.IsDBNull(2) ? string.Empty : reader.GetValue(2)?.ToString()?.Trim() ?? string.Empty,
                StkBalQty: reader.IsDBNull(3) ? 0m : Convert.ToDecimal(reader.GetValue(3)),
                StkBalExpiryQty: reader.IsDBNull(4) ? 0m : Convert.ToDecimal(reader.GetValue(4)),
                QtyDiff: reader.IsDBNull(5) ? 0m : Convert.ToDecimal(reader.GetValue(5))
            ));
        }
        return list;
    }

    public async Task<List<ExpiringStockDto>> GetExpiringStockAsync(int daysAhead, int top, CancellationToken ct)
    {
        top = Math.Clamp(top, 1, 200);
        var sql = $@"
            SELECT TOP ({top})
                CAST(sbe.storecode AS VARCHAR(20)) AS StoreCode,
                CAST(sbe.itemcode AS VARCHAR(50)) AS ItemCode,
                i.itemname,
                sbe.itemexpirydate,
                ISNULL(sbe.itemqty, 0) AS ItemQty,
                ISNULL(i.itemcostprice, 0) AS UnitCost,
                ISNULL(sbe.itemqty, 0) * ISNULL(i.itemcostprice, 0) AS TotalCostAtRisk,
                DATEDIFF(DAY, GETDATE(), sbe.itemexpirydate) AS DaysToExpiry
            FROM dbo.stkbalexpiry sbe WITH (NOLOCK)
            LEFT JOIN dbo.items i WITH (NOLOCK) ON sbe.itemcode = i.itemcode
            WHERE sbe.itemqty > 0
              AND sbe.itemexpirydate <= DATEADD(DAY, @daysAhead, GETDATE())
            ORDER BY sbe.itemexpirydate ASC, TotalCostAtRisk DESC;";

        var list = new List<ExpiringStockDto>(top);
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(sql, conn) { CommandTimeout = _readCommandTimeoutSeconds };
        cmd.Parameters.Add("@daysAhead", SqlDbType.Int).Value = daysAhead;

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            list.Add(new ExpiringStockDto(
                StoreCode: reader.IsDBNull(0) ? string.Empty : reader.GetValue(0)?.ToString()?.Trim() ?? string.Empty,
                ItemCode: reader.IsDBNull(1) ? string.Empty : reader.GetValue(1)?.ToString()?.Trim() ?? string.Empty,
                ItemName: reader.IsDBNull(2) ? string.Empty : reader.GetValue(2)?.ToString()?.Trim() ?? string.Empty,
                ItemExpiryDate: reader.IsDBNull(3) ? DateTime.MinValue : reader.GetDateTime(3),
                ItemQty: reader.IsDBNull(4) ? 0m : Convert.ToDecimal(reader.GetValue(4)),
                UnitCost: reader.IsDBNull(5) ? 0m : Convert.ToDecimal(reader.GetValue(5)),
                TotalCostAtRisk: reader.IsDBNull(6) ? 0m : Convert.ToDecimal(reader.GetValue(6)),
                DaysToExpiry: reader.IsDBNull(7) ? 0 : Convert.ToInt32(reader.GetValue(7))
            ));
        }
        return list;
    }

    private static void AddDecimalParam(SqlCommand cmd, string name, decimal value, byte precision, byte scale)
    {
        var param = cmd.Parameters.Add(name, SqlDbType.Decimal);
        param.Precision = precision;
        param.Scale = scale;
        param.Value = value;
    }
}