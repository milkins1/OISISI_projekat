using System.Windows;
using System.Windows.Input;
using Oisisi.Core.DAO;
using Oisisi.Core.Services;
using Oisisi.WpfClient.Controllers;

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
    private readonly PosetiociView _posetiociView;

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

        PosetilacController posetilacController = new PosetilacController(_posetilacService, _adresaService);
        _posetiociView = new PosetiociView(posetilacController);
        PosetiociTabelaPlaceholder.Content = _posetiociView;
    }

    private void FocusSearch(object sender, ExecutedRoutedEventArgs e)
    {
        SearchTextBox.Focus();
        SearchTextBox.SelectAll();
    }
}