using System.Globalization;
using System.Windows;
using Oisisi.WpfClient.Controllers;
using Oisisi.WpfClient.DTO;

namespace Oisisi.WpfClient.Views;

public partial class AutorWindow : Window
{
    private readonly AutorController _controller;
    private readonly int _autorId;

    public AutorWindow(AutorController controller, AutorDTO? autor = null)
    {
        _controller = controller;
        _autorId = autor?.Id ?? 0;

        InitializeComponent();
        Title = autor == null ? "Dodavanje autora" : "Izmena autora";
        DataContext = autor;
        AdresaComboBox.ItemsSource = _controller.SveAdrese();
        AdresaComboBox.SelectedValue = autor?.AdresaId;
        DatumRodjenjaPicker.SelectedDate = autor?.DatumRodjenja;
    }

    private void Unos_Promenjen(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded)
        {
            return;
        }

        string? greska = ValidirajUnos(out _);
        GreskaText.Text = greska ?? string.Empty;
        PotvrdiButton.IsEnabled = greska == null;
    }

    private string? ValidirajUnos(out AutorDTO? unos)
    {
        unos = null;
        if (AdresaComboBox.Items.Count == 0)
        {
            return "Za unos autora potrebna je najmanje jedna postojeća adresa.";
        }

        CultureInfo kultura = DatumRodjenjaPicker.Language.GetSpecificCulture();
        if (!DateTime.TryParse(DatumRodjenjaPicker.Text, kultura, DateTimeStyles.None, out DateTime datumRodjenja))
        {
            return "Unesite ispravan datum rođenja.";
        }

        if (AdresaComboBox.SelectedValue is not int adresaId)
        {
            return "Izaberite adresu autora.";
        }

        if (!int.TryParse(GodineIskustvaTextBox.Text, out int godineIskustva))
        {
            return "Unesite godine iskustva kao ceo broj.";
        }

        unos = new AutorDTO
        {
            Id = _autorId,
            Ime = ImeTextBox.Text,
            Prezime = PrezimeTextBox.Text,
            DatumRodjenja = datumRodjenja.Date,
            AdresaId = adresaId,
            KontaktTelefon = TelefonTextBox.Text,
            Email = EmailTextBox.Text,
            BrojLicneKarte = BrojLicneKarteTextBox.Text,
            GodineIskustva = godineIskustva
        };
        return _controller.Validiraj(unos);
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        string? greska = ValidirajUnos(out AutorDTO? unos);
        if (greska != null || unos == null)
        {
            GreskaText.Text = greska ?? string.Empty;
            return;
        }

        greska = _controller.Sacuvaj(unos);
        if (greska != null)
        {
            GreskaText.Text = greska;
            return;
        }

        DialogResult = true;
    }
}
