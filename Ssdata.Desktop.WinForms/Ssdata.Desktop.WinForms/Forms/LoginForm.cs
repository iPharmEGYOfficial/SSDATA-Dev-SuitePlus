using Ssdata.Desktop.WinForms.Services;

namespace Ssdata.Desktop.WinForms.Forms;

public partial class LoginForm : Form
{
    private readonly ApiClientService _api;

    public LoginForm(ApiClientService apiClient)
    {
        InitializeComponent();
        _api = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        txtApiUrl.Text = _api.BaseUrl;
    }

    private void ChkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    private async void BtnLogin_Click(object? sender, EventArgs e)
    {
        lblStatus.ForeColor = Color.Firebrick;
        lblStatus.Text = string.Empty;

        var baseUrl = txtApiUrl.Text.Trim();
        var userId = txtUserId.Text.Trim();
        var password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            lblStatus.Text = "يرجى إدخال عنوان الخادم (API Base URL).";
            txtApiUrl.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrEmpty(password))
        {
            lblStatus.Text = "يرجى إدخال كود/اسم المستخدم وكلمة المرور.";
            if (string.IsNullOrWhiteSpace(userId))
                txtUserId.Focus();
            else
                txtPassword.Focus();
            return;
        }

        try
        {
            SetBusyState(true, "جاري الاتصال بالخادم والتحقق من البيانات...");
            _api.SetBaseUrl(baseUrl);
            await _api.LoginAsync(userId, password);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            SetBusyState(false, string.Empty);
            lblStatus.ForeColor = Color.Firebrick;
            lblStatus.Text = ex.Message;
            txtPassword.SelectAll();
            txtPassword.Focus();
        }
    }

    private void SetBusyState(bool busy, string message)
    {
        btnLogin.Enabled = !busy;
        btnCancel.Enabled = !busy;
        txtApiUrl.Enabled = !busy;
        txtUserId.Enabled = !busy;
        txtPassword.Enabled = !busy;
        chkShowPassword.Enabled = !busy;
        UseWaitCursor = busy;

        if (!string.IsNullOrEmpty(message))
        {
            lblStatus.ForeColor = Color.FromArgb(23, 111, 166);
            lblStatus.Text = message;
        }
    }
}