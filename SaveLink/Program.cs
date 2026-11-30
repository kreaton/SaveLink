using Velopack;

namespace SaveLink;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Must run first: handles Velopack's install/update/uninstall hooks and may exit the process.
        VelopackApp.Build().Run();

        // Check GitHub for a newer version in the background; it installs after the app closes.
        BackgroundUpdate.Start(Services.UpdateService.RepoUrl);

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());

        BackgroundUpdate.ApplyOnExit();
    }
}
