using Microsoft.UI.Xaml.Controls;
using PacManUno.ViewModels;

namespace PacManUno.Views
{
    public sealed partial class TelaMenu : Page
    {
        public TelaMenu()
        {
            this.InitializeComponent();
            this.DataContext = new MenuViewModel();
        }

        public MenuViewModel ViewModel => (MenuViewModel)DataContext;
    }
}
