namespace Ssdata.Desktop.WinForms.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlTopBar = null!;
    private Label lblAppTitle = null!;
    private Label lblSessionInfo = null!;
    private Button btnRefreshAll = null!;
    private TabControl tabMain = null!;

    // Tab 1: Catalog & Stock
    private TabPage tabCatalogStock = null!;
    private Panel pnlFilterBar = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private Button btnLoadItems = null!;
    private Label lblBranch = null!;
    private TextBox txtBranchCode = null!;
    private Label lblStore = null!;
    private TextBox txtStoreCode = null!;
    private Button btnLoadStock = null!;
    private Button btnClearFilters = null!;
    private Button btnSendToTx = null!;
    private Panel pnlGridFooter = null!;
    private Label lblGridStatus = null!;
    private TableLayoutPanel tblGrids = null!;
    private GroupBox grpItems = null!;
    private GroupBox grpStock = null!;
    private DataGridView dgvItems = null!;
    private DataGridView dgvStock = null!;

    // Tab 2: Stock Transaction
    private TabPage tabStockTx = null!;
    private GroupBox grpTxForm = null!;
    private Label lblTxBranch = null!;
    private TextBox txtTxBranch = null!;
    private Label lblTxDocCode = null!;
    private TextBox txtTxDocCode = null!;
    private Label lblTxDocNumber = null!;
    private NumericUpDown numTxDocNumber = null!;
    private Label lblTxDocDate = null!;
    private DateTimePicker dtpTxDocDate = null!;
    private Label lblTxStore = null!;
    private TextBox txtTxStore = null!;
    private Label lblTxItemCode = null!;
    private TextBox txtTxItemCode = null!;
    private Label lblTxQtyDelta = null!;
    private NumericUpDown numTxQtyDelta = null!;
    private Label lblTxUnitPrice = null!;
    private NumericUpDown numTxUnitPrice = null!;
    private Label lblTxSalePrice = null!;
    private NumericUpDown numTxSalePrice = null!;
    private CheckBox chkTxHasExpiry = null!;
    private DateTimePicker dtpTxExpiry = null!;
    private Button btnPostTx = null!;
    private Button btnNewTx = null!;
    private Label lblTxResult = null!;

    // Tab 3: Close Shift
    private TabPage tabShift = null!;
    private GroupBox grpShiftForm = null!;
    private Label lblShiftBranch = null!;
    private TextBox txtShiftBranch = null!;
    private Label lblShiftCashier = null!;
    private TextBox txtShiftCashier = null!;
    private Label lblShiftPayType = null!;
    private TextBox txtShiftPayType = null!;
    private Label lblShiftCashInHand = null!;
    private NumericUpDown numShiftCashInHand = null!;
    private Label lblShiftSales = null!;
    private NumericUpDown numShiftSales = null!;
    private Label lblShiftReturns = null!;
    private NumericUpDown numShiftReturns = null!;
    private Label lblShiftNetValue = null!;
    private Button btnCalcNet = null!;
    private Button btnCloseShift = null!;
    private Button btnResetShift = null!;
    private Label lblShiftResult = null!;

    // Tab 4: Reports & Audit
    private TabPage tabReportsAudit = null!;
    private Panel pnlReportsBar = null!;
    private ComboBox cmbReportType = null!;
    private Label lblReportTop = null!;
    private NumericUpDown numReportTop = null!;
    private Label lblExpiryDays = null!;
    private NumericUpDown numExpiryDays = null!;
    private Button btnLoadReport = null!;
    private Label lblReportStatus = null!;
    private DataGridView dgvReport = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTopBar = new Panel();
        lblAppTitle = new Label();
        lblSessionInfo = new Label();
        btnRefreshAll = new Button();
        tabMain = new TabControl();
        tabCatalogStock = new TabPage();
        tblGrids = new TableLayoutPanel();
        grpItems = new GroupBox();
        dgvItems = new DataGridView();
        grpStock = new GroupBox();
        dgvStock = new DataGridView();
        pnlFilterBar = new Panel();
        lblSearch = new Label();
        txtSearch = new TextBox();
        btnLoadItems = new Button();
        lblBranch = new Label();
        txtBranchCode = new TextBox();
        lblStore = new Label();
        txtStoreCode = new TextBox();
        btnLoadStock = new Button();
        btnClearFilters = new Button();
        btnSendToTx = new Button();
        pnlGridFooter = new Panel();
        lblGridStatus = new Label();
        tabStockTx = new TabPage();
        grpTxForm = new GroupBox();
        lblTxBranch = new Label();
        txtTxBranch = new TextBox();
        lblTxDocCode = new Label();
        txtTxDocCode = new TextBox();
        lblTxDocNumber = new Label();
        numTxDocNumber = new NumericUpDown();
        lblTxDocDate = new Label();
        dtpTxDocDate = new DateTimePicker();
        lblTxStore = new Label();
        txtTxStore = new TextBox();
        lblTxItemCode = new Label();
        txtTxItemCode = new TextBox();
        lblTxQtyDelta = new Label();
        numTxQtyDelta = new NumericUpDown();
        lblTxUnitPrice = new Label();
        numTxUnitPrice = new NumericUpDown();
        lblTxSalePrice = new Label();
        numTxSalePrice = new NumericUpDown();
        chkTxHasExpiry = new CheckBox();
        dtpTxExpiry = new DateTimePicker();
        btnPostTx = new Button();
        btnNewTx = new Button();
        lblTxResult = new Label();
        tabShift = new TabPage();
        grpShiftForm = new GroupBox();
        lblShiftBranch = new Label();
        txtShiftBranch = new TextBox();
        lblShiftCashier = new Label();
        txtShiftCashier = new TextBox();
        lblShiftPayType = new Label();
        txtShiftPayType = new TextBox();
        lblShiftCashInHand = new Label();
        numShiftCashInHand = new NumericUpDown();
        lblShiftSales = new Label();
        numShiftSales = new NumericUpDown();
        lblShiftReturns = new Label();
        numShiftReturns = new NumericUpDown();
        lblShiftNetValue = new Label();
        btnCalcNet = new Button();
        btnCloseShift = new Button();
        btnResetShift = new Button();
        lblShiftResult = new Label();
        tabReportsAudit = new TabPage();
        pnlReportsBar = new Panel();
        cmbReportType = new ComboBox();
        lblReportTop = new Label();
        numReportTop = new NumericUpDown();
        lblExpiryDays = new Label();
        numExpiryDays = new NumericUpDown();
        btnLoadReport = new Button();
        lblReportStatus = new Label();
        dgvReport = new DataGridView();

        pnlTopBar.SuspendLayout();
        tabMain.SuspendLayout();
        tabCatalogStock.SuspendLayout();
        tblGrids.SuspendLayout();
        grpItems.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
        grpStock.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStock).BeginInit();
        pnlFilterBar.SuspendLayout();
        pnlGridFooter.SuspendLayout();
        tabStockTx.SuspendLayout();
        grpTxForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numTxDocNumber).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numTxQtyDelta).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numTxUnitPrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numTxSalePrice).BeginInit();
        tabShift.SuspendLayout();
        grpShiftForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numShiftCashInHand).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numShiftSales).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numShiftReturns).BeginInit();
        tabReportsAudit.SuspendLayout();
        pnlReportsBar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numReportTop).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numExpiryDays).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
        SuspendLayout();

        pnlTopBar.BackColor = Color.FromArgb(23, 63, 95);
        pnlTopBar.Controls.Add(lblAppTitle);
        pnlTopBar.Controls.Add(lblSessionInfo);
        pnlTopBar.Controls.Add(btnRefreshAll);
        pnlTopBar.Dock = DockStyle.Top;
        pnlTopBar.Location = new Point(0, 0);
        pnlTopBar.Margin = new Padding(4);
        pnlTopBar.Name = "pnlTopBar";
        pnlTopBar.Size = new Size(1548, 70);
        pnlTopBar.TabIndex = 1;

        lblAppTitle.AutoSize = true;
        lblAppTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblAppTitle.ForeColor = Color.White;
        lblAppTitle.Location = new Point(25, 19);
        lblAppTitle.Name = "lblAppTitle";
        lblAppTitle.Text = "النظام التشغيلي للصيدلية - Ssdata";

        lblSessionInfo.AutoSize = true;
        lblSessionInfo.Font = new Font("Segoe UI", 9.5F);
        lblSessionInfo.ForeColor = Color.FromArgb(215, 232, 245);
        lblSessionInfo.Location = new Point(450, 22);
        lblSessionInfo.Name = "lblSessionInfo";
        lblSessionInfo.Text = "الجلسة: غير متصل";

        btnRefreshAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefreshAll.BackColor = Color.FromArgb(37, 128, 186);
        btnRefreshAll.FlatAppearance.BorderSize = 0;
        btnRefreshAll.FlatStyle = FlatStyle.Flat;
        btnRefreshAll.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnRefreshAll.ForeColor = Color.White;
        btnRefreshAll.Location = new Point(1358, 15);
        btnRefreshAll.Name = "btnRefreshAll";
        btnRefreshAll.Size = new Size(165, 40);
        btnRefreshAll.Text = "تحديث البيانات";
        btnRefreshAll.UseVisualStyleBackColor = false;
        btnRefreshAll.Click += BtnRefreshAll_Click;

        tabMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabMain.Controls.Add(tabCatalogStock);
        tabMain.Controls.Add(tabStockTx);
        tabMain.Controls.Add(tabShift);
        tabMain.Controls.Add(tabReportsAudit);
        tabMain.Font = new Font("Segoe UI", 9.5F);
        tabMain.Location = new Point(0, 70);
        tabMain.Margin = new Padding(4);
        tabMain.Name = "tabMain";
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(1550, 855);
        tabMain.TabIndex = 0;

        // Dock ترتيب الإضافة: Bottom ثم Top ثم Fill حتى لا ينضغط شريط الحالة السفلي
        tabCatalogStock.Controls.Add(pnlGridFooter);
        tabCatalogStock.Controls.Add(pnlFilterBar);
        tabCatalogStock.Controls.Add(tblGrids);
        tabCatalogStock.Location = new Point(4, 30);
        tabCatalogStock.Margin = new Padding(4);
        tabCatalogStock.Name = "tabCatalogStock";
        tabCatalogStock.Padding = new Padding(10);
        tabCatalogStock.Size = new Size(1542, 821);
        tabCatalogStock.TabIndex = 0;
        tabCatalogStock.Text = "الأصناف والأرصدة";

        tblGrids.ColumnCount = 1;
        tblGrids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblGrids.Controls.Add(grpItems, 0, 0);
        tblGrids.Controls.Add(grpStock, 0, 1);
        tblGrids.Dock = DockStyle.Fill;
        tblGrids.Location = new Point(10, 88);
        tblGrids.Margin = new Padding(4);
        tblGrids.Name = "tblGrids";
        tblGrids.RowCount = 2;
        tblGrids.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tblGrids.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tblGrids.Size = new Size(1522, 675);

        grpItems.Controls.Add(dgvItems);
        grpItems.Dock = DockStyle.Fill;
        grpItems.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpItems.Location = new Point(4, 4);
        grpItems.Margin = new Padding(4);
        grpItems.Name = "grpItems";
        grpItems.Padding = new Padding(4);
        grpItems.Size = new Size(1514, 329);
        grpItems.TabStop = false;
        grpItems.Text = "كتالوج الأصناف";

        dgvItems.AllowUserToAddRows = false;
        dgvItems.AllowUserToDeleteRows = false;
        dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvItems.ColumnHeadersHeight = 29;
        dgvItems.Dock = DockStyle.Fill;
        dgvItems.Font = new Font("Segoe UI", 9F);
        dgvItems.Location = new Point(4, 26);
        dgvItems.Margin = new Padding(4);
        dgvItems.Name = "dgvItems";
        dgvItems.ReadOnly = true;
        dgvItems.RowHeadersWidth = 51;
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvItems.Size = new Size(1506, 299);
        dgvItems.CellClick += DgvItems_CellClick;

        grpStock.Controls.Add(dgvStock);
        grpStock.Dock = DockStyle.Fill;
        grpStock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpStock.Location = new Point(4, 341);
        grpStock.Margin = new Padding(4);
        grpStock.Name = "grpStock";
        grpStock.Padding = new Padding(4);
        grpStock.Size = new Size(1514, 330);
        grpStock.TabStop = false;
        grpStock.Text = "أرصدة المخزون";

        dgvStock.AllowUserToAddRows = false;
        dgvStock.AllowUserToDeleteRows = false;
        dgvStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvStock.ColumnHeadersHeight = 29;
        dgvStock.Dock = DockStyle.Fill;
        dgvStock.Font = new Font("Segoe UI", 9F);
        dgvStock.Location = new Point(4, 26);
        dgvStock.Margin = new Padding(4);
        dgvStock.Name = "dgvStock";
        dgvStock.ReadOnly = true;
        dgvStock.RowHeadersWidth = 51;
        dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStock.Size = new Size(1506, 300);

        pnlFilterBar.Controls.Add(lblSearch);
        pnlFilterBar.Controls.Add(txtSearch);
        pnlFilterBar.Controls.Add(btnLoadItems);
        pnlFilterBar.Controls.Add(lblBranch);
        pnlFilterBar.Controls.Add(txtBranchCode);
        pnlFilterBar.Controls.Add(lblStore);
        pnlFilterBar.Controls.Add(txtStoreCode);
        pnlFilterBar.Controls.Add(btnLoadStock);
        pnlFilterBar.Controls.Add(btnClearFilters);
        pnlFilterBar.Controls.Add(btnSendToTx);
        pnlFilterBar.Dock = DockStyle.Top;
        pnlFilterBar.Location = new Point(10, 10);
        pnlFilterBar.Margin = new Padding(4);
        pnlFilterBar.Name = "pnlFilterBar";
        pnlFilterBar.Size = new Size(1522, 78);

        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(15, 25);
        lblSearch.Name = "lblSearch";
        lblSearch.Text = "بحث صنف:";

        txtSearch.Location = new Point(102, 20);
        txtSearch.Margin = new Padding(4);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(205, 29);

        btnLoadItems.BackColor = Color.FromArgb(23, 111, 166);
        btnLoadItems.FlatAppearance.BorderSize = 0;
        btnLoadItems.FlatStyle = FlatStyle.Flat;
        btnLoadItems.ForeColor = Color.White;
        btnLoadItems.Location = new Point(320, 19);
        btnLoadItems.Margin = new Padding(4);
        btnLoadItems.Name = "btnLoadItems";
        btnLoadItems.Size = new Size(132, 35);
        btnLoadItems.Text = "جلب الأصناف";
        btnLoadItems.UseVisualStyleBackColor = false;
        btnLoadItems.Click += BtnLoadItems_Click;

        lblBranch.AutoSize = true;
        lblBranch.Location = new Point(475, 25);
        lblBranch.Name = "lblBranch";
        lblBranch.Text = "الفرع:";

        txtBranchCode.Location = new Point(528, 20);
        txtBranchCode.Margin = new Padding(4);
        txtBranchCode.Name = "txtBranchCode";
        txtBranchCode.Size = new Size(89, 29);

        lblStore.AutoSize = true;
        lblStore.Location = new Point(630, 25);
        lblStore.Name = "lblStore";
        lblStore.Text = "المخزن:";

        txtStoreCode.Location = new Point(692, 20);
        txtStoreCode.Margin = new Padding(4);
        txtStoreCode.Name = "txtStoreCode";
        txtStoreCode.Size = new Size(89, 29);

        btnLoadStock.BackColor = Color.FromArgb(23, 111, 166);
        btnLoadStock.FlatAppearance.BorderSize = 0;
        btnLoadStock.FlatStyle = FlatStyle.Flat;
        btnLoadStock.ForeColor = Color.White;
        btnLoadStock.Location = new Point(795, 19);
        btnLoadStock.Margin = new Padding(4);
        btnLoadStock.Name = "btnLoadStock";
        btnLoadStock.Size = new Size(135, 35);
        btnLoadStock.Text = "جلب الأرصدة";
        btnLoadStock.UseVisualStyleBackColor = false;
        btnLoadStock.Visible = true;
        btnLoadStock.Click += BtnLoadStock_Click;

        btnClearFilters.Location = new Point(942, 19);
        btnClearFilters.Margin = new Padding(4);
        btnClearFilters.Name = "btnClearFilters";
        btnClearFilters.Size = new Size(120, 35);
        btnClearFilters.Text = "مسح الفلاتر";
        btnClearFilters.UseVisualStyleBackColor = true;
        btnClearFilters.Click += BtnClearFilters_Click;

        btnSendToTx.Location = new Point(1075, 19);
        btnSendToTx.Margin = new Padding(4);
        btnSendToTx.Name = "btnSendToTx";
        btnSendToTx.Size = new Size(172, 35);
        btnSendToTx.Text = "نقل الصنف للحركة";
        btnSendToTx.UseVisualStyleBackColor = true;
        btnSendToTx.Click += BtnSendToTx_Click;

        pnlGridFooter.Controls.Add(lblGridStatus);
        pnlGridFooter.Dock = DockStyle.Bottom;
        pnlGridFooter.Location = new Point(10, 763);
        pnlGridFooter.Margin = new Padding(4);
        pnlGridFooter.MinimumSize = new Size(0, 44);
        pnlGridFooter.Name = "pnlGridFooter";
        pnlGridFooter.Size = new Size(1522, 48);

        lblGridStatus.AutoSize = true;
        lblGridStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblGridStatus.ForeColor = Color.FromArgb(23, 111, 166);
        lblGridStatus.Location = new Point(15, 6);
        lblGridStatus.MaximumSize = new Size(1490, 40);
        lblGridStatus.Name = "lblGridStatus";
        lblGridStatus.Text = "جاهز";

        tabStockTx.Controls.Add(grpTxForm);
        tabStockTx.Location = new Point(4, 30);
        tabStockTx.Margin = new Padding(4);
        tabStockTx.Name = "tabStockTx";
        tabStockTx.Padding = new Padding(20);
        tabStockTx.Size = new Size(1542, 821);
        tabStockTx.TabIndex = 1;
        tabStockTx.Text = "حركة مخزون";

        grpTxForm.Controls.Add(lblTxBranch);
        grpTxForm.Controls.Add(txtTxBranch);
        grpTxForm.Controls.Add(lblTxDocCode);
        grpTxForm.Controls.Add(txtTxDocCode);
        grpTxForm.Controls.Add(lblTxDocNumber);
        grpTxForm.Controls.Add(numTxDocNumber);
        grpTxForm.Controls.Add(lblTxDocDate);
        grpTxForm.Controls.Add(dtpTxDocDate);
        grpTxForm.Controls.Add(lblTxStore);
        grpTxForm.Controls.Add(txtTxStore);
        grpTxForm.Controls.Add(lblTxItemCode);
        grpTxForm.Controls.Add(txtTxItemCode);
        grpTxForm.Controls.Add(lblTxQtyDelta);
        grpTxForm.Controls.Add(numTxQtyDelta);
        grpTxForm.Controls.Add(lblTxUnitPrice);
        grpTxForm.Controls.Add(numTxUnitPrice);
        grpTxForm.Controls.Add(lblTxSalePrice);
        grpTxForm.Controls.Add(numTxSalePrice);
        grpTxForm.Controls.Add(chkTxHasExpiry);
        grpTxForm.Controls.Add(dtpTxExpiry);
        grpTxForm.Controls.Add(btnPostTx);
        grpTxForm.Controls.Add(btnNewTx);
        grpTxForm.Controls.Add(lblTxResult);
        grpTxForm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpTxForm.Location = new Point(25, 22);
        grpTxForm.Margin = new Padding(4);
        grpTxForm.Name = "grpTxForm";
        grpTxForm.Padding = new Padding(4);
        grpTxForm.Size = new Size(1025, 456);
        grpTxForm.TabStop = false;
        grpTxForm.Text = "بيانات ترحيل حركة المخزون";

        lblTxBranch.AutoSize = true;
        lblTxBranch.Font = new Font("Segoe UI", 9.5F);
        lblTxBranch.Location = new Point(30, 48);
        lblTxBranch.Name = "lblTxBranch";
        lblTxBranch.Text = "كود الفرع:";

        txtTxBranch.Font = new Font("Segoe UI", 9.5F);
        txtTxBranch.Location = new Point(181, 42);
        txtTxBranch.Margin = new Padding(4);
        txtTxBranch.Name = "txtTxBranch";
        txtTxBranch.Size = new Size(205, 29);

        lblTxDocCode.AutoSize = true;
        lblTxDocCode.Font = new Font("Segoe UI", 9.5F);
        lblTxDocCode.Location = new Point(30, 98);
        lblTxDocCode.Name = "lblTxDocCode";
        lblTxDocCode.Text = "كود المستند:";

        txtTxDocCode.Font = new Font("Segoe UI", 9.5F);
        txtTxDocCode.Location = new Point(181, 92);
        txtTxDocCode.Margin = new Padding(4);
        txtTxDocCode.Name = "txtTxDocCode";
        txtTxDocCode.Size = new Size(205, 29);
        txtTxDocCode.Text = "ADJ";

        lblTxDocNumber.AutoSize = true;
        lblTxDocNumber.Font = new Font("Segoe UI", 9.5F);
        lblTxDocNumber.Location = new Point(30, 148);
        lblTxDocNumber.Name = "lblTxDocNumber";
        lblTxDocNumber.Text = "رقم المستند:";

        numTxDocNumber.Font = new Font("Segoe UI", 9.5F);
        numTxDocNumber.Location = new Point(181, 142);
        numTxDocNumber.Margin = new Padding(4);
        numTxDocNumber.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
        numTxDocNumber.Name = "numTxDocNumber";
        numTxDocNumber.Size = new Size(206, 29);
        numTxDocNumber.Value = new decimal(new int[] { 1, 0, 0, 0 });

        lblTxDocDate.AutoSize = true;
        lblTxDocDate.Font = new Font("Segoe UI", 9.5F);
        lblTxDocDate.Location = new Point(30, 198);
        lblTxDocDate.Name = "lblTxDocDate";
        lblTxDocDate.Text = "تاريخ المستند:";

        dtpTxDocDate.CustomFormat = "yyyy-MM-dd";
        dtpTxDocDate.Font = new Font("Segoe UI", 9.5F);
        dtpTxDocDate.Format = DateTimePickerFormat.Custom;
        dtpTxDocDate.Location = new Point(181, 192);
        dtpTxDocDate.Margin = new Padding(4);
        dtpTxDocDate.Name = "dtpTxDocDate";
        dtpTxDocDate.Size = new Size(230, 29);

        lblTxStore.AutoSize = true;
        lblTxStore.Font = new Font("Segoe UI", 9.5F);
        lblTxStore.Location = new Point(30, 248);
        lblTxStore.Name = "lblTxStore";
        lblTxStore.Text = "كود المخزن:";

        txtTxStore.Font = new Font("Segoe UI", 9.5F);
        txtTxStore.Location = new Point(181, 242);
        txtTxStore.Margin = new Padding(4);
        txtTxStore.Name = "txtTxStore";
        txtTxStore.Size = new Size(205, 29);

        lblTxItemCode.AutoSize = true;
        lblTxItemCode.Font = new Font("Segoe UI", 9.5F);
        lblTxItemCode.Location = new Point(481, 48);
        lblTxItemCode.Name = "lblTxItemCode";
        lblTxItemCode.Text = "كود الصنف:";

        txtTxItemCode.Font = new Font("Segoe UI", 9.5F);
        txtTxItemCode.Location = new Point(644, 42);
        txtTxItemCode.Margin = new Padding(4);
        txtTxItemCode.Name = "txtTxItemCode";
        txtTxItemCode.Size = new Size(268, 29);

        lblTxQtyDelta.AutoSize = true;
        lblTxQtyDelta.Font = new Font("Segoe UI", 9.5F);
        lblTxQtyDelta.Location = new Point(481, 98);
        lblTxQtyDelta.Name = "lblTxQtyDelta";
        lblTxQtyDelta.Text = "فرق الكمية (+/-):";

        numTxQtyDelta.DecimalPlaces = 2;
        numTxQtyDelta.Font = new Font("Segoe UI", 9.5F);
        numTxQtyDelta.Location = new Point(644, 92);
        numTxQtyDelta.Margin = new Padding(4);
        numTxQtyDelta.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numTxQtyDelta.Minimum = new decimal(new int[] { 1000000, 0, 0, int.MinValue });
        numTxQtyDelta.Name = "numTxQtyDelta";
        numTxQtyDelta.Size = new Size(269, 29);

        lblTxUnitPrice.AutoSize = true;
        lblTxUnitPrice.Font = new Font("Segoe UI", 9.5F);
        lblTxUnitPrice.Location = new Point(481, 148);
        lblTxUnitPrice.Name = "lblTxUnitPrice";
        lblTxUnitPrice.Text = "سعر الوحدة:";

        numTxUnitPrice.DecimalPlaces = 2;
        numTxUnitPrice.Font = new Font("Segoe UI", 9.5F);
        numTxUnitPrice.Location = new Point(644, 142);
        numTxUnitPrice.Margin = new Padding(4);
        numTxUnitPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numTxUnitPrice.Name = "numTxUnitPrice";
        numTxUnitPrice.Size = new Size(269, 29);

        lblTxSalePrice.AutoSize = true;
        lblTxSalePrice.Font = new Font("Segoe UI", 9.5F);
        lblTxSalePrice.Location = new Point(481, 198);
        lblTxSalePrice.Name = "lblTxSalePrice";
        lblTxSalePrice.Text = "سعر البيع:";

        numTxSalePrice.DecimalPlaces = 2;
        numTxSalePrice.Font = new Font("Segoe UI", 9.5F);
        numTxSalePrice.Location = new Point(644, 192);
        numTxSalePrice.Margin = new Padding(4);
        numTxSalePrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numTxSalePrice.Name = "numTxSalePrice";
        numTxSalePrice.Size = new Size(269, 29);

        chkTxHasExpiry.AutoSize = true;
        chkTxHasExpiry.Font = new Font("Segoe UI", 9.5F);
        chkTxHasExpiry.Location = new Point(481, 248);
        chkTxHasExpiry.Margin = new Padding(4);
        chkTxHasExpiry.Name = "chkTxHasExpiry";
        chkTxHasExpiry.Text = "تحديد صلاحية:";
        chkTxHasExpiry.UseVisualStyleBackColor = true;
        chkTxHasExpiry.CheckedChanged += ChkTxHasExpiry_CheckedChanged;

        dtpTxExpiry.CustomFormat = "yyyy-MM-dd";
        dtpTxExpiry.Enabled = false;
        dtpTxExpiry.Font = new Font("Segoe UI", 9.5F);
        dtpTxExpiry.Format = DateTimePickerFormat.Custom;
        dtpTxExpiry.Location = new Point(644, 242);
        dtpTxExpiry.Margin = new Padding(4);
        dtpTxExpiry.Name = "dtpTxExpiry";
        dtpTxExpiry.Size = new Size(268, 29);

        btnPostTx.BackColor = Color.FromArgb(23, 111, 166);
        btnPostTx.FlatAppearance.BorderSize = 0;
        btnPostTx.FlatStyle = FlatStyle.Flat;
        btnPostTx.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnPostTx.ForeColor = Color.White;
        btnPostTx.Location = new Point(181, 315);
        btnPostTx.Margin = new Padding(4);
        btnPostTx.Name = "btnPostTx";
        btnPostTx.Size = new Size(206, 45);
        btnPostTx.Text = "ترحيل الحركة";
        btnPostTx.UseVisualStyleBackColor = false;
        btnPostTx.Click += BtnPostTx_Click;

        btnNewTx.Font = new Font("Segoe UI", 9.5F);
        btnNewTx.Location = new Point(408, 315);
        btnNewTx.Margin = new Padding(4);
        btnNewTx.Name = "btnNewTx";
        btnNewTx.Size = new Size(169, 45);
        btnNewTx.Text = "حركة جديدة";
        btnNewTx.UseVisualStyleBackColor = true;
        btnNewTx.Click += BtnNewTx_Click;

        lblTxResult.AutoSize = true;
        lblTxResult.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTxResult.Location = new Point(30, 390);
        lblTxResult.MaximumSize = new Size(960, 50);
        lblTxResult.Name = "lblTxResult";

        tabShift.Controls.Add(grpShiftForm);
        tabShift.Location = new Point(4, 30);
        tabShift.Margin = new Padding(4);
        tabShift.Name = "tabShift";
        tabShift.Padding = new Padding(20);
        tabShift.Size = new Size(1542, 821);
        tabShift.TabIndex = 2;
        tabShift.Text = "إقفال الوردية";

        grpShiftForm.Controls.Add(lblShiftBranch);
        grpShiftForm.Controls.Add(txtShiftBranch);
        grpShiftForm.Controls.Add(lblShiftCashier);
        grpShiftForm.Controls.Add(txtShiftCashier);
        grpShiftForm.Controls.Add(lblShiftPayType);
        grpShiftForm.Controls.Add(txtShiftPayType);
        grpShiftForm.Controls.Add(lblShiftCashInHand);
        grpShiftForm.Controls.Add(numShiftCashInHand);
        grpShiftForm.Controls.Add(lblShiftSales);
        grpShiftForm.Controls.Add(numShiftSales);
        grpShiftForm.Controls.Add(lblShiftReturns);
        grpShiftForm.Controls.Add(numShiftReturns);
        grpShiftForm.Controls.Add(lblShiftNetValue);
        grpShiftForm.Controls.Add(btnCalcNet);
        grpShiftForm.Controls.Add(btnCloseShift);
        grpShiftForm.Controls.Add(btnResetShift);
        grpShiftForm.Controls.Add(lblShiftResult);
        grpShiftForm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpShiftForm.Location = new Point(25, 22);
        grpShiftForm.Margin = new Padding(4);
        grpShiftForm.Name = "grpShiftForm";
        grpShiftForm.Padding = new Padding(4);
        grpShiftForm.Size = new Size(1025, 412);
        grpShiftForm.TabStop = false;
        grpShiftForm.Text = "تسوية وإقفال الوردية";

        lblShiftBranch.AutoSize = true;
        lblShiftBranch.Font = new Font("Segoe UI", 9.5F);
        lblShiftBranch.Location = new Point(30, 48);
        lblShiftBranch.Name = "lblShiftBranch";
        lblShiftBranch.Text = "كود الفرع:";

        txtShiftBranch.Font = new Font("Segoe UI", 9.5F);
        txtShiftBranch.Location = new Point(194, 42);
        txtShiftBranch.Margin = new Padding(4);
        txtShiftBranch.Name = "txtShiftBranch";
        txtShiftBranch.Size = new Size(205, 29);

        lblShiftCashier.AutoSize = true;
        lblShiftCashier.Font = new Font("Segoe UI", 9.5F);
        lblShiftCashier.Location = new Point(30, 98);
        lblShiftCashier.Name = "lblShiftCashier";
        lblShiftCashier.Text = "كود الكاشير:";

        txtShiftCashier.Font = new Font("Segoe UI", 9.5F);
        txtShiftCashier.Location = new Point(194, 92);
        txtShiftCashier.Margin = new Padding(4);
        txtShiftCashier.Name = "txtShiftCashier";
        txtShiftCashier.Size = new Size(205, 29);

        lblShiftPayType.AutoSize = true;
        lblShiftPayType.Font = new Font("Segoe UI", 9.5F);
        lblShiftPayType.Location = new Point(30, 148);
        lblShiftPayType.Name = "lblShiftPayType";
        lblShiftPayType.Text = "نوع الدفع:";

        txtShiftPayType.Font = new Font("Segoe UI", 9.5F);
        txtShiftPayType.Location = new Point(194, 142);
        txtShiftPayType.Margin = new Padding(4);
        txtShiftPayType.Name = "txtShiftPayType";
        txtShiftPayType.Size = new Size(205, 29);
        txtShiftPayType.Text = "CASH";

        lblShiftCashInHand.AutoSize = true;
        lblShiftCashInHand.Font = new Font("Segoe UI", 9.5F);
        lblShiftCashInHand.Location = new Point(475, 48);
        lblShiftCashInHand.Name = "lblShiftCashInHand";
        lblShiftCashInHand.Text = "النقدية باليد:";

        numShiftCashInHand.DecimalPlaces = 2;
        numShiftCashInHand.Font = new Font("Segoe UI", 9.5F);
        numShiftCashInHand.Location = new Point(644, 42);
        numShiftCashInHand.Margin = new Padding(4);
        numShiftCashInHand.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
        numShiftCashInHand.Name = "numShiftCashInHand";
        numShiftCashInHand.Size = new Size(225, 29);

        lblShiftSales.AutoSize = true;
        lblShiftSales.Font = new Font("Segoe UI", 9.5F);
        lblShiftSales.Location = new Point(475, 98);
        lblShiftSales.Name = "lblShiftSales";
        lblShiftSales.Text = "إجمالي المبيعات:";

        numShiftSales.DecimalPlaces = 2;
        numShiftSales.Font = new Font("Segoe UI", 9.5F);
        numShiftSales.Location = new Point(644, 92);
        numShiftSales.Margin = new Padding(4);
        numShiftSales.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
        numShiftSales.Name = "numShiftSales";
        numShiftSales.Size = new Size(225, 29);

        lblShiftReturns.AutoSize = true;
        lblShiftReturns.Font = new Font("Segoe UI", 9.5F);
        lblShiftReturns.Location = new Point(475, 148);
        lblShiftReturns.Name = "lblShiftReturns";
        lblShiftReturns.Text = "إجمالي المرتجع:";

        numShiftReturns.DecimalPlaces = 2;
        numShiftReturns.Font = new Font("Segoe UI", 9.5F);
        numShiftReturns.Location = new Point(644, 142);
        numShiftReturns.Margin = new Padding(4);
        numShiftReturns.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
        numShiftReturns.Name = "numShiftReturns";
        numShiftReturns.Size = new Size(225, 29);

        lblShiftNetValue.AutoSize = true;
        lblShiftNetValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblShiftNetValue.ForeColor = Color.FromArgb(23, 111, 166);
        lblShiftNetValue.Location = new Point(475, 200);
        lblShiftNetValue.Name = "lblShiftNetValue";
        lblShiftNetValue.Text = "الصافي: 0.00";

        btnCalcNet.Font = new Font("Segoe UI", 9.5F);
        btnCalcNet.Location = new Point(644, 192);
        btnCalcNet.Margin = new Padding(4);
        btnCalcNet.Name = "btnCalcNet";
        btnCalcNet.Size = new Size(225, 38);
        btnCalcNet.Text = "حساب الصافي";
        btnCalcNet.UseVisualStyleBackColor = true;
        btnCalcNet.Click += BtnCalcNet_Click;

        btnCloseShift.BackColor = Color.FromArgb(23, 111, 166);
        btnCloseShift.FlatAppearance.BorderSize = 0;
        btnCloseShift.FlatStyle = FlatStyle.Flat;
        btnCloseShift.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCloseShift.ForeColor = Color.White;
        btnCloseShift.Location = new Point(194, 265);
        btnCloseShift.Margin = new Padding(4);
        btnCloseShift.Name = "btnCloseShift";
        btnCloseShift.Size = new Size(206, 45);
        btnCloseShift.Text = "إقفال الوردية";
        btnCloseShift.UseVisualStyleBackColor = false;
        btnCloseShift.Click += BtnCloseShift_Click;

        btnResetShift.Font = new Font("Segoe UI", 9.5F);
        btnResetShift.Location = new Point(420, 265);
        btnResetShift.Margin = new Padding(4);
        btnResetShift.Name = "btnResetShift";
        btnResetShift.Size = new Size(169, 45);
        btnResetShift.Text = "تفريغ الحقول";
        btnResetShift.UseVisualStyleBackColor = true;
        btnResetShift.Click += BtnResetShift_Click;

        lblShiftResult.AutoSize = true;
        lblShiftResult.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblShiftResult.Location = new Point(30, 338);
        lblShiftResult.MaximumSize = new Size(960, 50);
        lblShiftResult.Name = "lblShiftResult";

        tabReportsAudit.Controls.Add(dgvReport);
        tabReportsAudit.Controls.Add(pnlReportsBar);
        tabReportsAudit.Location = new Point(4, 30);
        tabReportsAudit.Margin = new Padding(4);
        tabReportsAudit.Name = "tabReportsAudit";
        tabReportsAudit.Padding = new Padding(10);
        tabReportsAudit.Size = new Size(1542, 821);
        tabReportsAudit.TabIndex = 3;
        tabReportsAudit.Text = "التقارير والرقابة";

        pnlReportsBar.Controls.Add(cmbReportType);
        pnlReportsBar.Controls.Add(lblReportTop);
        pnlReportsBar.Controls.Add(numReportTop);
        pnlReportsBar.Controls.Add(lblExpiryDays);
        pnlReportsBar.Controls.Add(numExpiryDays);
        pnlReportsBar.Controls.Add(btnLoadReport);
        pnlReportsBar.Controls.Add(lblReportStatus);
        pnlReportsBar.Dock = DockStyle.Top;
        pnlReportsBar.Location = new Point(10, 10);
        pnlReportsBar.Name = "pnlReportsBar";
        pnlReportsBar.Size = new Size(1522, 92);

        cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbReportType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        cmbReportType.Location = new Point(15, 14);
        cmbReportType.Name = "cmbReportType";
        cmbReportType.Size = new Size(280, 32);

        lblReportTop.AutoSize = true;
        lblReportTop.Location = new Point(312, 20);
        lblReportTop.Name = "lblReportTop";
        lblReportTop.Text = "الحد (Top):";

        numReportTop.Location = new Point(392, 16);
        numReportTop.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
        numReportTop.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numReportTop.Name = "numReportTop";
        numReportTop.Size = new Size(85, 29);
        numReportTop.Value = new decimal(new int[] { 30, 0, 0, 0 });

        lblExpiryDays.AutoSize = true;
        lblExpiryDays.Location = new Point(495, 20);
        lblExpiryDays.Name = "lblExpiryDays";
        lblExpiryDays.Text = "أيام الصلاحية:";

        numExpiryDays.Location = new Point(595, 16);
        numExpiryDays.Maximum = new decimal(new int[] { 730, 0, 0, 0 });
        numExpiryDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numExpiryDays.Name = "numExpiryDays";
        numExpiryDays.Size = new Size(85, 29);
        numExpiryDays.Value = new decimal(new int[] { 90, 0, 0, 0 });

        btnLoadReport.BackColor = Color.FromArgb(23, 111, 166);
        btnLoadReport.FlatAppearance.BorderSize = 0;
        btnLoadReport.FlatStyle = FlatStyle.Flat;
        btnLoadReport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLoadReport.ForeColor = Color.White;
        btnLoadReport.Location = new Point(698, 13);
        btnLoadReport.Name = "btnLoadReport";
        btnLoadReport.Size = new Size(165, 36);
        btnLoadReport.Text = "عرض التقرير";
        btnLoadReport.UseVisualStyleBackColor = false;
        btnLoadReport.Click += BtnLoadReport_Click;

        lblReportStatus.AutoSize = true;
        lblReportStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblReportStatus.ForeColor = Color.FromArgb(23, 111, 166);
        lblReportStatus.Location = new Point(15, 52);
        lblReportStatus.MaximumSize = new Size(1490, 38);
        lblReportStatus.Name = "lblReportStatus";
        lblReportStatus.Text = "اختر نوع التقرير ثم اضغط \"عرض التقرير\".";

        dgvReport.AllowUserToAddRows = false;
        dgvReport.AllowUserToDeleteRows = false;
        dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvReport.ColumnHeadersHeight = 29;
        dgvReport.Dock = DockStyle.Fill;
        dgvReport.Font = new Font("Segoe UI", 9F);
        dgvReport.Location = new Point(10, 102);
        dgvReport.Name = "dgvReport";
        dgvReport.ReadOnly = true;
        dgvReport.RowHeadersWidth = 51;
        dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReport.Size = new Size(1522, 709);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1548, 915);
        Controls.Add(tabMain);
        Controls.Add(pnlTopBar);
        Margin = new Padding(4);
        MinimumSize = new Size(1296, 788);
        Name = "MainForm";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "النظام التشغيلي للصيدلية - Ssdata";

        pnlTopBar.ResumeLayout(false);
        pnlTopBar.PerformLayout();
        tabMain.ResumeLayout(false);
        tabCatalogStock.ResumeLayout(false);
        tblGrids.ResumeLayout(false);
        grpItems.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
        grpStock.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvStock).EndInit();
        pnlFilterBar.ResumeLayout(false);
        pnlFilterBar.PerformLayout();
        pnlGridFooter.ResumeLayout(false);
        pnlGridFooter.PerformLayout();
        tabStockTx.ResumeLayout(false);
        grpTxForm.ResumeLayout(false);
        grpTxForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numTxDocNumber).EndInit();
        ((System.ComponentModel.ISupportInitialize)numTxQtyDelta).EndInit();
        ((System.ComponentModel.ISupportInitialize)numTxUnitPrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)numTxSalePrice).EndInit();
        tabShift.ResumeLayout(false);
        grpShiftForm.ResumeLayout(false);
        grpShiftForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numShiftCashInHand).EndInit();
        ((System.ComponentModel.ISupportInitialize)numShiftSales).EndInit();
        ((System.ComponentModel.ISupportInitialize)numShiftReturns).EndInit();
        tabReportsAudit.ResumeLayout(false);
        pnlReportsBar.ResumeLayout(false);
        pnlReportsBar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numReportTop).EndInit();
        ((System.ComponentModel.ISupportInitialize)numExpiryDays).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
        ResumeLayout(false);
    }
}