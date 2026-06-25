using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using PacManUno.Commands;
using PacManUno.Services;

namespace PacManUno.ViewModels;

// O MenuViewModel é quem manda na Tela de Menu.
// Ele decide o que os botões fazem e avisa a interface quando precisa mudar de tela.
public class MenuViewModel : INotifyPropertyChanged
{
    public event EventHandler? RequestStartGame;
    public event EventHandler? RequestShowScores;
    public event EventHandler? RequestExit;

    // Guarda o caminho da imagem atual do botão de som (alto-falante ligado ou com um 'x')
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



    // Estes 'Commands' são ações ligadas diretamente aos botões lá no XAML.
    public ICommand IniciarJogoCommand { get; }
    public ICommand AlternarSomCommand { get; }
    public ICommand SairCommand { get; }
    public ICommand VerRecordesCommand { get; }

    public MenuViewModel()
    {
        SomImagemCaminho = !AudioController.IsMuted ? "ms-appx:///Assets/Images/desligarsom.png" : "ms-appx:///Assets/Images/ligarsom.png";

        IniciarJogoCommand = new RelayCommand(ExecuteIniciarJogo);
        AlternarSomCommand = new RelayCommand(ExecuteAlternarSom);
        SairCommand = new RelayCommand(ExecuteSair);
        VerRecordesCommand = new RelayCommand(ExecuteVerRecordes);
    }

    // Dispara um "aviso" pedindo pra trocar pra tela de Jogo
    private void ExecuteIniciarJogo(object? obj)
    {
        AudioController.TocarEfeito("Botao.wav");
        RequestStartGame?.Invoke(this, EventArgs.Empty);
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

    private void ExecuteSair(object? obj)
    {
        AudioController.TocarEfeito("Botao.wav");
        RequestExit?.Invoke(this, EventArgs.Empty);
    }

    private void ExecuteVerRecordes(object? obj)
    {
        AudioController.TocarEfeito("Botao.wav");
        RequestShowScores?.Invoke(this, EventArgs.Empty);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

