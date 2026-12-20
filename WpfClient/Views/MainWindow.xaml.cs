using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Oisisi.Core.DAO;
using Oisisi.Core.Services;
using Oisisi.WpfClient.Controllers;
using Oisisi.WpfClient.DTO;

namespace Oisisi.WpfClient.Views;

public partial class MainWindow : Window
{
    public static RoutedUICommand EditEntityCommand { get; } = new(
        "Izmeni", nameof(EditEntityCommand), typeof(MainWindow),
        new InputGestureCollection { new KeyGesture(Key.E, ModifierKeys.Control) });

    public static RoutedUICommand SearchEntitiesCommand { get; } = new(
        "Pretraži", nameof(SearchEntitiesCommand), typeof(MainWindow));

    private readonly PosetilacService _posetilacService;
    private readonly AdresaService _adresaService;
    private readonly PosetilacController _posetilacController;
    private readonly PosetiociView _posetiociView;
    private readonly AutorController _autorController;
    private readonly AutoriView _autoriView;
    private readonly KnjigaController _knjigaController;
    private readonly KnjigeView _knjigeView;
    private readonly IzdavacService _izdavacService;
    private readonly StatusBarView _statusBar;
    private readonly MenuBarView _menuBar;
    private readonly TabControl _tabovi;

    public MainWindow()
    {
        InitializeComponent();
        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;

        PosetilacDao posetilacDao = new PosetilacDao();
        KupovinaDao kupovinaDao = new KupovinaDao();
        AdresaDao adresaDao = new AdresaDao();
        AutorDao autorDao = new AutorDao();
        IzdavacDao izdavacDao = new IzdavacDao();
        KnjigaDao knjigaDao = new KnjigaDao();

        _posetilacService = new PosetilacService(posetilacDao, kupovinaDao);
        _adresaService = new AdresaService(adresaDao, autorDao, posetilacDao);

        _posetilacController = new PosetilacController(_posetilacService, _adresaService);
        _posetiociView = new PosetiociView(_posetilacController);
        PosetiociTabelaPlaceholder.Content = _posetiociView;

        KnjigaService knjigaService = new KnjigaService(knjigaDao, autorDao, izdavacDao, kupovinaDao, posetilacDao);
        AutorService autorService = new AutorService(autorDao, adresaDao, izdavacDao, knjigaDao);
        _autorController = new AutorController(autorService, _adresaService);
        _autoriView = new AutoriView(_autorController);
        AutoriTabelaPlaceholder.Content = _autoriView;

        _izdavacService = new IzdavacService(izdavacDao);
        _knjigaController = new KnjigaController(knjigaService, autorService, _izdavacService);
        _knjigeView = new KnjigeView(_knjigaController);
        KnjigeTabelaPlaceholder.Content = _knjigeView;

        _tabovi = (TabControl)PosetiociTab.Parent;
        _tabovi.SelectionChanged += Tabovi_SelectionChanged;

        _statusBar = new StatusBarView();
        StatusBarPlaceholder.Content = _statusBar;
        _statusBar.PostaviTab("Posetioci");

        _menuBar = new MenuBarView();
        _menuBar.OtvoriEntitet += OtvoriEntitet;
        _menuBar.OtvoriAbout += OtvoriAbout;
        MenuPlaceholder.Content = _menuBar;

        CommandBindings.Add(new CommandBinding(ApplicationCommands.Close, Zatvori_Executed));
        CommandBindings.Add(new CommandBinding(ApplicationCommands.New, Dodaj_Executed, Dodaj_CanExecute));
        CommandBindings.Add(new CommandBinding(EditEntityCommand, Izmeni_Executed, IzabraniRed_CanExecute));

        // Obradi brisanje entiteta pre nego što DataGrid presretne komandu Delete.
        CommandBinding brisanje = new CommandBinding(ApplicationCommands.Delete, Obrisi_Executed, IzabraniRed_CanExecute);
        brisanje.PreviewCanExecute += IzabraniRed_CanExecute;
        brisanje.PreviewExecuted += Obrisi_Executed;
        CommandBindings.Add(brisanje);
    }

    private void Zatvori_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        Close();
    }

    private void Dodaj_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        if (_tabovi.SelectedItem == PosetiociTab)
        {
            DodajPosetiocaWindow dijalog = new DodajPosetiocaWindow(_posetilacController) { Owner = this };
            dijalog.ShowDialog();
        }
        else if (_tabovi.SelectedItem == KnjigeTab)
        {
            KnjigaWindow dijalog = new KnjigaWindow(_knjigaController) { Owner = this };
            dijalog.ShowDialog();
        }
        else if (_tabovi.SelectedItem == AutoriTab)
        {
            AutorWindow dijalog = new AutorWindow(_autorController) { Owner = this };
            dijalog.ShowDialog();
        }
    }

    private void Dodaj_CanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = _tabovi.SelectedItem == PosetiociTab || _tabovi.SelectedItem == KnjigeTab || _tabovi.SelectedItem == AutoriTab;
    }

    private void IzabraniRed_CanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = (_tabovi.SelectedItem == PosetiociTab && _posetiociView.Selektovani != null) ||
                       (_tabovi.SelectedItem == KnjigeTab && _knjigeView.Selektovana != null) ||
                       (_tabovi.SelectedItem == AutoriTab && _autoriView.Selektovani != null);
    }

    private void Izmeni_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        if (_tabovi.SelectedItem == PosetiociTab && _posetiociView.Selektovani is PosetilacDTO posetilac)
        {
            IzmeniPosetiocaWindow dijalog = new IzmeniPosetiocaWindow(_posetilacController, posetilac) { Owner = this };
            dijalog.ShowDialog();
        }
        else if (_tabovi.SelectedItem == KnjigeTab && _knjigeView.Selektovana is KnjigaDTO knjiga)
        {
            KnjigaWindow dijalog = new KnjigaWindow(_knjigaController, knjiga) { Owner = this };
            dijalog.ShowDialog();
        }
        else if (_tabovi.SelectedItem == AutoriTab && _autoriView.Selektovani is AutorDTO autor)
        {
            AutorWindow dijalog = new AutorWindow(_autorController, autor) { Owner = this };
            dijalog.ShowDialog();
        }
    }

    private void Obrisi_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        if (_tabovi.SelectedItem == PosetiociTab && _posetiociView.Selektovani is PosetilacDTO posetilac)
        {
            ObrisiPosetioca(posetilac);
        }
        else if (_tabovi.SelectedItem == KnjigeTab && _knjigeView.Selektovana is KnjigaDTO knjiga)
        {
            ObrisiKnjigu(knjiga);
        }
        else if (_tabovi.SelectedItem == AutoriTab && _autoriView.Selektovani is AutorDTO autor)
        {
            ObrisiAutora(autor);
        }
    }

    private void ObrisiAutora(AutorDTO autor)
    {
        MessageBoxResult odgovor = MessageBox.Show(this,
            $"Da li ste sigurni da želite da obrišete autora {autor.Ime} {autor.Prezime}?",
            "Brisanje autora", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);

        if (odgovor == MessageBoxResult.Yes && _autorController.Obrisi(autor) is string greska)
        {
            MessageBox.Show(this, greska, "Brisanje autora nije moguće", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void ObrisiPosetioca(PosetilacDTO posetilac)
    {
        MessageBoxResult odgovor = MessageBox.Show(
            $"Da li ste sigurni da želite da obrišete posetioca {posetilac.Ime} {posetilac.Prezime}?",
            "Brisanje posetioca",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (odgovor == MessageBoxResult.Yes)
        {
            _posetilacController.Obrisi(posetilac);
        }
    }

    private void ObrisiKnjigu(KnjigaDTO knjiga)
    {
        MessageBoxResult odgovor = MessageBox.Show(this,
            $"Da li ste sigurni da želite da obrišete knjigu „{knjiga.Naziv}“?\n" +
            "Biće uklonjene i njene kupovine i stavke sa lista želja.",
            "Brisanje knjige", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);

        if (odgovor == MessageBoxResult.Yes)
        {
            string? greska = _knjigaController.Obrisi(knjiga);
            if (greska != null)
            {
                MessageBox.Show(this, greska, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void OtvoriEntitet(int indeks)
    {
        if (indeks < 3)
        {
            _tabovi.SelectedIndex = indeks;
        }
        else
        {
            IzdavaciWindow prozor = new IzdavaciWindow(_izdavacService);
            prozor.Owner = this;
            prozor.ShowDialog();
        }
    }

    private void OtvoriAbout()
    {
        AboutWindow prozor = new AboutWindow();
        prozor.Owner = this;
        prozor.ShowDialog();
    }

    private void Tabovi_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        CommandManager.InvalidateRequerySuggested();

        // Događaj iz tabele (DataGrid) "curi" do TabControl-a, pa ga ovdje preskačemo.
        if (e.OriginalSource != sender)
        {
            return;
        }

        if (sender is TabControl tabovi && tabovi.SelectedItem is TabItem tab)
        {
            _statusBar.PostaviTab(tab.Header?.ToString() ?? "");
        }
    }

    private void FocusSearch(object sender, ExecutedRoutedEventArgs e)
    {
        SearchTextBox.Focus();
        SearchTextBox.SelectAll();
    }
}
