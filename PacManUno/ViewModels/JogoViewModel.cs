using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using PacManUno.Commands;
using PacManUno.Services;

namespace PacManUno.ViewModels;

public class JogoViewModel : INotifyPropertyChanged
{
    private string _somImagemCaminho = string.Empty;
    public string SomImagemCaminho
    {
        get => _somImagemCaminho;
        set
        {
            if (_somImagemCaminho != value)
            {
                _somImagemCaminho = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand AlternarSomCommand { get; }

    public JogoViewModel()
    {
        AtualizarIconeSom();
        AlternarSomCommand = new RelayCommand(ExecuteAlternarSom);
    }

    private void ExecuteAlternarSom(object? obj)
    {
        AudioController.TocarEfeito("Botao.wav");
        AudioController.AlternarMudo("Start-Music.wav");
        AtualizarIconeSom();
    }

    private void AtualizarIconeSom()
    {
        if (AudioController.IsMuted)
            SomImagemCaminho = "ms-appx:///Assets/Images/ligarsom.png";
        else
            SomImagemCaminho = "ms-appx:///Assets/Images/desligarsom.png";
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
