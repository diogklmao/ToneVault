using Microsoft.VisualBasic.ApplicationServices;

namespace ToneVault.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        new DesktopApplication().Run(args);
    }
}

internal sealed class DesktopApplication : WindowsFormsApplicationBase
{
    public DesktopApplication()
    {
        IsSingleInstance = true;
        ShutdownStyle = ShutdownMode.AfterMainFormCloses;
    }

    protected override void OnCreateMainForm()
    {
        MainForm = new StudioWindow(CommandLineArgs.ToArray());
    }

    protected override void OnStartupNextInstance(StartupNextInstanceEventArgs e)
    {
        base.OnStartupNextInstance(e);
        if (MainForm?.WindowState == FormWindowState.Minimized)
            MainForm.WindowState = FormWindowState.Normal;
        e.BringToForeground = true;
    }
}
