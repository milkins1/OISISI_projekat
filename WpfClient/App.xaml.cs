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
        string prethodniPodaci = Path.GetFullPath(Path.Combine("..", "..", "..", "Data"));

        for (DirectoryInfo? direktorijum = new(AppContext.BaseDirectory);
             direktorijum != null;
             direktorijum = direktorijum.Parent)
        {
            if (!File.Exists(Path.Combine(direktorijum.FullName, "OISISI.sln")))
            {
                continue;
            }

            string wpfPodaci = Path.Combine(direktorijum.FullName, "WpfClient", "Data");
            if (ImaPodatke(wpfPodaci))
            {
                return wpfPodaci;
            }

            return ImaPodatke(prethodniPodaci)
                ? prethodniPodaci
                : Path.Combine(direktorijum.FullName, "ConsoleClient", "Data");
        }

        return ImaPodatke(prethodniPodaci)
            ? prethodniPodaci
            : Path.Combine(AppContext.BaseDirectory, "Data");
    }

    private static bool ImaPodatke(string direktorijum)
    {
        string[] datoteke = ["adrese.txt", "autori.txt", "izdavaci.txt", "knjige.txt", "kupovine.txt", "posetioci.txt"];
        return datoteke.Select(ime => new FileInfo(Path.Combine(direktorijum, ime)))
            .Any(datoteka => datoteka.Exists && datoteka.Length > 0);
    }
}
