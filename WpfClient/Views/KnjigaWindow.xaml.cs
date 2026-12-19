using System.Globalization;
using System.Windows;
using Oisisi.Core.Models;
using Oisisi.WpfClient.Controllers;
using Oisisi.WpfClient.DTO;

namespace Oisisi.WpfClient.Views;

public partial class KnjigaWindow : Window
{
    private readonly KnjigaController _controller;
    private readonly int _knjigaId;

    public KnjigaWindow(KnjigaController controller, KnjigaDTO? knjiga = null)
    {
        _controller = controller;
        _knjigaId = knjiga?.Id ?? 0;

        InitializeComponent();
        Title = knjiga == null ? "Dodavanje knjige" : "Izmena knjige";
        DataContext = knjiga;

        List<Autor> autori = _controller.SviAutori();
        AutoriListBox.ItemsSource = autori;
        IzdavacComboBox.ItemsSource = _controller.SviIzdavaci();

        if (knjiga != null)
        {
            foreach (int autorId in knjiga.AutoriIds)
            {
                if (autori.Find(a => a.Id == autorId) is Autor autor)
                {
                    AutoriListBox.SelectedItems.Add(autor);
                }
            }
            IzdavacComboBox.SelectedValue = knjiga.IzdavacId;
        }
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

    private string? ValidirajUnos(out Knjiga? knjiga)
    {
        knjiga = null;
        if (AutoriListBox.Items.Count == 0 || IzdavacComboBox.Items.Count == 0)
        {
            return "Za unos knjige potreban je najmanje jedan autor i jedan izdavač.";
        }

        if (!int.TryParse(GodinaTextBox.Text, out int godinaIzdanja))
        {
            return "Unesite godinu izdanja kao ceo broj.";
        }

        if (!decimal.TryParse(CenaTextBox.Text.Trim().Replace(',', '.'),
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal cena))
        {
            return "Unesite ispravan iznos, na primer 1250,50.";
        }

        if (!int.TryParse(BrojStranaTextBox.Text, out int brojStrana))
        {
            return "Unesite broj strana kao ceo broj.";
        }

        knjiga = new Knjiga
        {
            Id = _knjigaId,
            Isbn = IsbnTextBox.Text.Trim(),
            Naziv = NazivTextBox.Text.Trim(),
            Zanr = ZanrTextBox.Text.Trim(),
            GodinaIzdanja = godinaIzdanja,
            Cena = cena,
            BrojStrana = brojStrana,
            AutoriIds = AutoriListBox.SelectedItems.Cast<Autor>().Select(autor => autor.Id).ToList(),
            IzdavacId = IzdavacComboBox.SelectedValue is int id ? id : 0
        };
        return _controller.Validiraj(knjiga);
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        string? greska = ValidirajUnos(out Knjiga? knjiga);
        if (greska != null || knjiga == null)
        {
            GreskaText.Text = greska ?? string.Empty;
            return;
        }

        greska = _controller.Sacuvaj(knjiga);
        if (greska != null)
        {
            GreskaText.Text = greska;
            return;
        }

        DialogResult = true;
    }
}
