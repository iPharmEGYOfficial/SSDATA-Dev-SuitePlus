using Ssdata.Desktop.WinForms.Forms;
using Ssdata.Desktop.WinForms.Services;

namespace Ssdata.Desktop.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var apiClient = new ApiClientService("http://localhost:5198");

        // إذا كنت تستخدم LoginForm كنافذة دخول أولاً:
        using var loginForm = new LoginForm(apiClient);
        if (loginForm.ShowDialog() != DialogResult.OK || apiClient.Session is null)
        {
            return;
        }

        using var mainForm = new MainForm(apiClient);
        Application.Run(mainForm);
    }
}