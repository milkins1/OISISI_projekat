using System.Windows.Controls;
using Oisisi.WpfClient.Controllers;
using Oisisi.WpfClient.DTO;

namespace Oisisi.WpfClient.Views;

public partial class PosetiociView : UserControl
{
    public PosetilacController Controller { get; }

    public PosetilacDTO? Selektovani => PosetiociGrid.SelectedItem as PosetilacDTO;

    public PosetiociView(PosetilacController controller)
    {
        InitializeComponent();
        Controller = controller;
        DataContext = controller;
    }
}