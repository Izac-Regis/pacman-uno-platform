using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using PacMan.Commands;
using PacMan.Services;

namespace PacMan.ViewModels
{
    public class MenuViewModel : INotifyPropertyChanged
    {
        private bool _somIcone;
        
        public event EventHandler RequestStartGame;
        public event EventHandler RequestShowScores;
        public event EventHandler RequestShowMenu;

        public MenuViewModel()
        {
            SomImagemCaminho = !AudioController.IsMuted ? "pack://siteoforigin:,,,/Images/desligarsom.png" : "pack://siteoforigin:,,,/Images/ligarsom.png";
            AtualizarIconeSom();
            Services.AudioController.PlayEffect("start");
            Recordes = new List<string> { "AAA - 1000", "BBB - 800", "CCC - 500" };

            IniciarJogoCommand = new RelayCommand(ExecuteIniciarJogo);
            AlternarSomCommand = new RelayCommand(ExecuteAlternarSom);
            SairCommand = new RelayCommand(ExecuteSair);
            VerRecordesCommand = new RelayCommand(ExecuteVerRecordes);
            VoltarMenuCommand = new RelayCommand(ExecuteVoltarMenu);
        }

        public ICommand IniciarJogoCommand { get; }
        public ICommand AlternarSomCommand { get; }
        public ICommand SairCommand { get; }
        public ICommand VerRecordesCommand { get; }
        public ICommand VoltarMenuCommand { get; }

        private string _somImagemCaminho;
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

        public List<string> Recordes { get; private set; }

        private void ExecuteIniciarJogo(object obj)
        {
            RequestStartGame?.Invoke(this, EventArgs.Empty);
        }

        private void ExecuteAlternarSom(object obj)
        {
            AudioController.ToggleMute();
            AtualizarIconeSom();
        }

        private void AtualizarIconeSom()
        {
            if (Services.AudioController.IsMuted)
                SomImagemCaminho = "pack://siteoforigin:,,,/Images/ligarsom.png"; 
            else
                SomImagemCaminho = "pack://siteoforigin:,,,/Images/desligarsom.png";
        }

        private void ExecuteSair(object obj)
        {
            Application.Current.Shutdown();
        }

        private void ExecuteVerRecordes(object obj)
        {
            RequestShowScores?.Invoke(this, EventArgs.Empty);
        }

        private void ExecuteVoltarMenu(object obj)
        {
            RequestShowMenu?.Invoke(this, EventArgs.Empty);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
