using Microsoft.UI.Xaml.Controls;
using PacManUno.Services;
using PacManUno.ViewModels;

namespace PacManUno.Views;

public sealed partial class TelaRecordes : Page
{
    public TelaRecordes()
    {
        this.InitializeComponent();
        this.DataContext = new RecordesViewModel();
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

