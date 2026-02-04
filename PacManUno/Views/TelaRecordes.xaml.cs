using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PacManUno.ViewModels;

namespace PacManUno.Views
{
    public sealed partial class TelaRecordes : Page
    {
        public TelaRecordes()
        {
            this.InitializeComponent();
            this.DataContext = new MenuViewModel(); // Reusing MenuViewModel as it has the list
        }

        private void BtnVoltar_Click(object sender, RoutedEventArgs e)
        {
            this.Frame.GoBack();
        }
    }
}
