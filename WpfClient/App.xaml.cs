using System.IO;
using System.Windows;
using Oisisi.Core.Utils;

namespace Oisisi.WpfClient;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        Storage.DataDirectory ??= PronadjiDirektorijumPodataka();
        base.OnStartup(e);
    }

    private static string PronadjiDirektorijumPodataka()
    {
        for (DirectoryInfo? direktorijum = new(AppContext.BaseDirectory);
             direktorijum != null;
             direktorijum = direktorijum.Parent)
        {
            if (File.Exists(Path.Combine(direktorijum.FullName, "OISISI.sln")))
            {
                return Path.Combine(direktorijum.FullName, "WpfClient", "Data");
            }
        }

        return Path.Combine(AppContext.BaseDirectory, "Data");
    }
}
