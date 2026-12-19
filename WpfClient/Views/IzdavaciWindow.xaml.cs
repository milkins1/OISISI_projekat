using System.Windows;
using Oisisi.Core.Services;

namespace Oisisi.WpfClient.Views;

public partial class IzdavaciWindow : Window
{
    public IzdavaciWindow(IzdavacService izdavacService)
    {
        InitializeComponent();
        IzdavaciGrid.ItemsSource = izdavacService.GetAll();
    }
}