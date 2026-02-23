using Microsoft.UI.Xaml.Controls;
using PacManUno.ViewModels;

using PacManUno.Services;

namespace PacManUno.Views
{
    public sealed partial class TelaMenu : Page
    {
        public TelaMenu()
        {
            this.InitializeComponent();
            this.DataContext = new MenuViewModel();
        }

        protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            AudioController.PararSomFantasma();
            DispatcherQueue.TryEnqueue(() => AudioController.TocarMusica("Start-Music.wav"));
        }

        protected override void OnNavigatedFrom(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            AudioController.PararMusica();
        }

        public MenuViewModel ViewModel => (MenuViewModel)DataContext;
    }
}

