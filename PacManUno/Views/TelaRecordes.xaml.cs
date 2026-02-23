using Microsoft.UI.Xaml.Controls;
using PacManUno.ViewModels;
using PacManUno.Services;

namespace PacManUno.Views
{
    public sealed partial class TelaRecordes : Page
    {
        public TelaRecordes()
        {
            this.InitializeComponent();
            this.DataContext = new MenuViewModel();
        }

        protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            AudioController.PararMusica();
        }

        private void BtnVoltar_Click(object? sender, RoutedEventArgs e)
        {
            AudioController.TocarEfeito("Botao.wav");
            this.Frame.GoBack();
        }
    }
}

