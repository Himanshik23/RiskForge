using PVFPE.Forms;
using PVFPE.Services;

namespace PVFPE;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // Show splash, then launch MainForm as the real application window
        var data = new DataService();
        var mainForm = new MainForm(data);

        var splash = new SplashForm(mainForm);
        splash.Show();

        Application.Run(mainForm);
    }
}
