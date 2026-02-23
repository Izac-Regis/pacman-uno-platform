using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using PacManUno.Commands;
using PacManUno.Services;

namespace PacManUno.ViewModels
{
    public class MenuViewModel : INotifyPropertyChanged
    {
        public event EventHandler? RequestStartGame;
        public event EventHandler? RequestShowScores;
        public event EventHandler? RequestExit;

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

        private List<string> _recordes = new List<string>();
        public List<string> Recordes
        {
            get => _recordes;
            set
            {
                _recordes = value;
                OnPropertyChanged();
            }
        }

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

            LoadScores();
        }

        private async void LoadScores()
        {
            var scores = await ScoreService.LoadScoresAsync();
            var list = new List<string>();
            foreach (var s in scores)
            {
                list.Add($"{s.Name} - {s.Score}");
            }
            Recordes = list;
        }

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
}

