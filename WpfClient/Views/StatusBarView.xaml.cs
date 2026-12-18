using System.Windows.Controls;
using System.Windows.Threading;

namespace Oisisi.WpfClient.Views;

public partial class StatusBarView : UserControl
{
    private readonly DispatcherTimer _timer = new();

    public StatusBarView()
    {
        InitializeComponent();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += Timer_Tick;
        _timer.Start();
        OsvjeziVrijeme();
    }

    public void PostaviTab(string naziv)
    {
        TabText.Text = $"Sajam knjiga - {naziv}";
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        OsvjeziVrijeme();
    }

    private void OsvjeziVrijeme()
    {
        VrijemeText.Text = DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy.");
    }
}