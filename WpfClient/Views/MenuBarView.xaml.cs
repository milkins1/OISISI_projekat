using System.Windows;
using System.Windows.Controls;

namespace Oisisi.WpfClient.Views;

public partial class MenuBarView : UserControl
{
    public event Action<int>? OtvoriEntitet;
    public event Action? OtvoriAbout;

    public MenuBarView()
    {
        InitializeComponent();
    }

    private void Otvori_Click(object sender, RoutedEventArgs e)
    {
        if (sender is MenuItem stavka && stavka.Tag is string tag && int.TryParse(tag, out int indeks))
        {
            OtvoriEntitet?.Invoke(indeks);
        }
    }

    private void About_Click(object sender, RoutedEventArgs e)
    {
        OtvoriAbout?.Invoke();
    }
}
