using System.Windows.Controls;
using Oisisi.WpfClient.Controllers;
using Oisisi.WpfClient.DTO;

namespace Oisisi.WpfClient.Views;

public partial class AutoriView : UserControl
{
    public AutorDTO? Selektovani => AutoriGrid.SelectedItem as AutorDTO;

    public AutoriView(AutorController controller)
    {
        InitializeComponent();
        DataContext = controller;
    }
}
