using System.Windows;
using Oisisi.Core.Models;
using Oisisi.WpfClient.Controllers;
using Oisisi.WpfClient.DTO;

namespace Oisisi.WpfClient.Views;

public partial class IzmeniPosetiocaWindow : Window
{
    private readonly PosetilacController _controller;

    public PosetilacDTO IzmenjeniPosetilac { get; }

    public IzmeniPosetiocaWindow(PosetilacController controller, PosetilacDTO selektovani)
    {
        InitializeComponent();
        _controller = controller;
        IzmenjeniPosetilac = selektovani.Kopiraj();

        StatusComboBox.ItemsSource = Enum.GetValues<Status>();
        AdresaComboBox.ItemsSource = _controller.SveAdrese();

        DataContext = IzmenjeniPosetilac;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        string? greska = _controller.Izmeni(IzmenjeniPosetilac);
        if (greska != null)
        {
            MessageBox.Show(greska, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        DialogResult = true;
    }
}