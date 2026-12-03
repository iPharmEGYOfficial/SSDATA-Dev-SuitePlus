namespace Ssdata.Desktop.WinForms.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblApiUrl = null!;
    private TextBox txtApiUrl = null!;
    private Label lblUserId = null!;
    private TextBox txtUserId = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private CheckBox chkShowPassword = null!;
    private Label lblStatus = null!;
    private Button btnLogin = null!;
    private Button btnCancel = null!;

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
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblApiUrl = new Label();
        txtApiUrl = new TextBox();
        lblUserId = new Label();
        txtUserId = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        chkShowPassword = new CheckBox();
        lblStatus = new Label();
        btnLogin = new Button();
        btnCancel = new Button();

        pnlHeader.SuspendLayout();
        SuspendLayout();

        pnlHeader.BackColor = Color.FromArgb(23, 63, 95);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(468, 78);

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(24, 14);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "تسجيل الدخول - نظام الصيدلية (Ssdata)";

        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(215, 232, 245);
        lblSubtitle.Location = new Point(26, 44);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Text = "أدخل بيانات الحساب وعنوان الخادم للمتابعة";

        lblApiUrl.AutoSize = true;
        lblApiUrl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblApiUrl.Location = new Point(26, 96);
        lblApiUrl.Name = "lblApiUrl";
        lblApiUrl.Text = "عنوان الخادم (API Base URL)";

        txtApiUrl.Font = new Font("Segoe UI", 10F);
        txtApiUrl.Location = new Point(26, 120);
        txtApiUrl.Name = "txtApiUrl";
        txtApiUrl.Size = new Size(416, 25);
        txtApiUrl.Text = "http://localhost:5198";

        lblUserId.AutoSize = true;
        lblUserId.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUserId.Location = new Point(26, 158);
        lblUserId.Name = "lblUserId";
        lblUserId.Text = "كود / اسم المستخدم";

        txtUserId.Font = new Font("Segoe UI", 10F);
        txtUserId.Location = new Point(26, 182);
        txtUserId.Name = "txtUserId";
        txtUserId.Size = new Size(416, 25);

        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPassword.Location = new Point(26, 220);
        lblPassword.Name = "lblPassword";
        lblPassword.Text = "كلمة المرور";

        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(26, 244);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(416, 25);
        txtPassword.UseSystemPasswordChar = true;

        chkShowPassword.AutoSize = true;
        chkShowPassword.Font = new Font("Segoe UI", 9F);
        chkShowPassword.Location = new Point(26, 275);
        chkShowPassword.Name = "chkShowPassword";
        chkShowPassword.Text = "إظهار كلمة المرور";
        chkShowPassword.UseVisualStyleBackColor = true;
        chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;

        lblStatus.Font = new Font("Segoe UI", 9F);
        lblStatus.ForeColor = Color.Firebrick;
        lblStatus.Location = new Point(26, 304);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(416, 40);

        btnLogin.BackColor = Color.FromArgb(23, 111, 166);
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(312, 356);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(130, 38);
        btnLogin.Text = "تسجيل الدخول";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += BtnLogin_Click;

        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Font = new Font("Segoe UI", 9.5F);
        btnCancel.Location = new Point(198, 356);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(104, 38);
        btnCancel.Text = "إلغاء";
        btnCancel.UseVisualStyleBackColor = true;

        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnCancel;
        ClientSize = new Size(468, 412);
        Controls.Add(btnCancel);
        Controls.Add(btnLogin);
        Controls.Add(lblStatus);
        Controls.Add(chkShowPassword);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtUserId);
        Controls.Add(lblUserId);
        Controls.Add(txtApiUrl);
        Controls.Add(lblApiUrl);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "تسجيل الدخول - Ssdata";

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}