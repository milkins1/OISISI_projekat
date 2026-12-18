using System.Windows;
using System.Windows.Input;

namespace Oisisi.WpfClient.Views;

public partial class MainWindow : Window
{
    public static RoutedUICommand EditEntityCommand { get; } = new(
        "Izmeni", nameof(EditEntityCommand), typeof(MainWindow),
        new InputGestureCollection { new KeyGesture(Key.E, ModifierKeys.Control) });

    public static RoutedUICommand SearchEntitiesCommand { get; } = new(
        "Pretraži", nameof(SearchEntitiesCommand), typeof(MainWindow));

    public MainWindow()
    {
        InitializeComponent();
        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;
    }

    private void FocusSearch(object sender, ExecutedRoutedEventArgs e)
    {
        SearchTextBox.Focus();
        SearchTextBox.SelectAll();
    }
}
