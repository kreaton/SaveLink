using Velopack;

namespace SaveLink;

internal static class Program
{
    private const string RepoUrl = "https://github.com/kreaton/SaveLink";

    [STAThread]
    private static void Main()
    {
        // Must run first: handles Velopack's install/update/uninstall hooks and may exit the process.
        // It installs an update that was downloaded earlier, but not while another copy is open: that would close it.
        VelopackApp.Build()
            .SetAutoApplyOnStartup(!Updater.IsAnotherCopyRunning())
            .Run();

        // Check GitHub for a newer version in the background; it installs after the app closes.
        Updater.Start(RepoUrl);

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());

        Updater.InstallOnExit();
    }
}
