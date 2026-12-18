using System.Windows;
using Oisisi.Core.Models;
using Oisisi.WpfClient.Controllers;
using Oisisi.WpfClient.DTO;

namespace Oisisi.WpfClient.Views;

public partial class DodajPosetiocaWindow : Window
{
    private readonly PosetilacController _controller;

    public PosetilacDTO NoviPosetilac { get; } = new();

    public DodajPosetiocaWindow(PosetilacController controller)
    {
        InitializeComponent();
        _controller = controller;

        StatusComboBox.ItemsSource = Enum.GetValues<Status>();
        AdresaComboBox.ItemsSource = _controller.SveAdrese();

        DataContext = NoviPosetilac;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        string? greska = _controller.Dodaj(NoviPosetilac);
        if (greska != null)
        {
            MessageBox.Show(greska, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        DialogResult = true;
    }
}