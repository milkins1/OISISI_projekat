using System.Windows.Controls;
using Oisisi.WpfClient.Controllers;
using Oisisi.WpfClient.DTO;

namespace Oisisi.WpfClient.Views;

public partial class KnjigeView : UserControl
{
    public KnjigaDTO? Selektovana => KnjigeGrid.SelectedItem as KnjigaDTO;

    public KnjigeView(KnjigaController controller)
    {
        InitializeComponent();
        DataContext = controller;
    }
}
