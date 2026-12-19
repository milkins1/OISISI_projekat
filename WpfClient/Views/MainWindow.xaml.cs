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

        _posetilacService = new PosetilacService(posetilacDao, kupovinaDao);
        _adresaService = new AdresaService(adresaDao, autorDao, posetilacDao);

        _posetilacController = new PosetilacController(_posetilacService, _adresaService);
        _posetiociView = new PosetiociView(_posetilacController);
        PosetiociTabelaPlaceholder.Content = _posetiociView;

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
        CommandBindings.Add(new CommandBinding(ApplicationCommands.New, Dodaj_Executed));
        CommandBindings.Add(new CommandBinding(EditEntityCommand, Izmeni_Executed, Posetilac_CanExecute));
        CommandBindings.Add(new CommandBinding(ApplicationCommands.Delete, Obrisi_Executed, Posetilac_CanExecute));
    }

    private void Zatvori_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        Close();
    }

    private void Dodaj_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        if (_tabovi.SelectedIndex == 0)
        {
            DodajPosetiocaWindow dijalog = new DodajPosetiocaWindow(_posetilacController);
            dijalog.Owner = this;
            dijalog.ShowDialog();
        }
        else
        {
            MessageBox.Show("Dodavanje za ovaj tab još nije implementirano.", "Dodavanje");
        }
    }

    // Izmjena i brisanje su aktivni samo u tabu Posetioci kad je izabran red.
    private void Posetilac_CanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = _tabovi.SelectedIndex == 0 && _posetiociView.Selektovani != null;
    }

    private void Izmeni_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        PosetilacDTO? izabran = _posetiociView.Selektovani;
        if (izabran == null)
        {
            return;
        }

        IzmeniPosetiocaWindow dijalog = new IzmeniPosetiocaWindow(_posetilacController, izabran);
        dijalog.Owner = this;
        dijalog.ShowDialog();
    }

    private void Obrisi_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        PosetilacDTO? izabran = _posetiociView.Selektovani;
        if (izabran == null)
        {
            return;
        }

        MessageBoxResult odgovor = MessageBox.Show(
            $"Da li ste sigurni da želite da obrišete posetioca {izabran.Ime} {izabran.Prezime}?",
            "Brisanje posetioca",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (odgovor == MessageBoxResult.Yes)
        {
            _posetilacController.Obrisi(izabran);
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
            MessageBox.Show("Prozor za upravljanje izdavačima još nije implementiran.", "Izdavači");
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