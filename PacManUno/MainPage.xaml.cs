using System;
using Microsoft.UI.Xaml.Controls;
using PacManUno.Views;
using PacManUno.ViewModels;

namespace PacManUno
{
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
            this.Loaded += MainPage_Loaded;
        }

        private void MainPage_Loaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            RootFrame.Navigated += RootFrame_Navigated;
            NavigateToMenu();
        }

        private void RootFrame_Navigated(object sender, Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            if (e.Content is TelaMenu menuPage)
            {
                menuPage.ViewModel.RequestStartGame += (s, args) => RootFrame.Navigate(typeof(TelaJogo));
                menuPage.ViewModel.RequestShowScores += (s, args) => RootFrame.Navigate(typeof(TelaRecordes));
                menuPage.ViewModel.RequestExit += (s, args) =>
                {
                    Application.Current.Exit();
                    Environment.Exit(0);
                };
            }
        }

        public void NavigateToMenu()
        {
            RootFrame.Navigate(typeof(TelaMenu));
        }
    }
}
