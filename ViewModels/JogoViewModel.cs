using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows;
using PacMan.Models;
using PacMan.Commands;

namespace PacMan.ViewModels
{
    public class JogoViewModel : INotifyPropertyChanged
    {
        private JogoModel _jogoModel;
        private string _pontuacaoTexto;

        public ObservableCollection<EntidadeModel> Entidades { get; private set; }
        public ICommand MoverCommand { get; private set; }

        public string PontuacaoTexto
        {
            get => _pontuacaoTexto;
            set
            {
                if (_pontuacaoTexto != value)
                {
                    _pontuacaoTexto = value;
                    OnPropertyChanged();
                }
            }
        }

        public JogoViewModel()
        {
            _jogoModel = new JogoModel();
            Entidades = new ObservableCollection<EntidadeModel>();

            _jogoModel.OnPacmanMoved += AtualizarView;
            _jogoModel.OnPontuacaoChanged += p => PontuacaoTexto = $"Score: {p}";
            _jogoModel.OnGameOver += () =>
            {
                Services.AudioController.Stop("waka");
                Services.AudioController.PlayEffect("death");
                MessageBox.Show("Game Over!");
            };
            _jogoModel.OnComerPonto += () =>
            {
                var ponto = System.Linq.Enumerable.FirstOrDefault(Entidades, e => e.Tipo == TipoEntidade.Ponto && e.X == _jogoModel.Pacman.X && e.Y == _jogoModel.Pacman.Y);
                if (ponto != null) Entidades.Remove(ponto);
            };

            MoverCommand = new RelayCommand(param =>
            {
                if (param is string direcao)
                {
                    _jogoModel.DefinirDirecao(direcao);
                }
            });

            AlternarSomCommand = new RelayCommand(ExecuteAlternarSom);
            AtualizarIconeSom();

            IniciarJogo();
        }

        private void IniciarJogo()
        {
            Services.AudioController.PlayEffect("start");
            _jogoModel.IniciarJogo();
            CarregarEntidades();
            PontuacaoTexto = "Score: 0";
        }

        private bool _animationToggle;
        private int _lastX, _lastY;

        private void CarregarEntidades()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                Entidades.Clear();
                foreach (var p in _jogoModel.Paredes) Entidades.Add(p);
                foreach (var p in _jogoModel.Pontos) Entidades.Add(p);
                foreach (var f in _jogoModel.Fantasmas) Entidades.Add(f);
                Entidades.Add(_jogoModel.Pacman);
                _lastX = _jogoModel.Pacman.X;
                _lastY = _jogoModel.Pacman.Y;
            });
        }

        public ICommand AlternarSomCommand { get; }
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

        private void ExecuteAlternarSom(object obj)
        {
            Services.AudioController.ToggleMute();
            AtualizarIconeSom();
        }

        private void AtualizarIconeSom()
        {
            if (Services.AudioController.IsMuted)
                SomImagemCaminho = "pack://siteoforigin:,,,/Images/ligarsom.png";
            else
                SomImagemCaminho = "pack://siteoforigin:,,,/Images/desligarsom.png";
        }

        private void AtualizarView()
        {
            _animationToggle = !_animationToggle;

            var pacman = _jogoModel.Pacman;
            bool isMoving = pacman.X != _lastX || pacman.Y != _lastY;
            _lastX = pacman.X;
            _lastY = pacman.Y;

            if (isMoving)
            {
                Services.AudioController.PlayLoop("waka");
                if (_animationToggle)
                {
                    string dir = _jogoModel.ProximaDirecao ?? "Direita";
                    pacman.ImagemCaminho = $"pack://siteoforigin:,,,/Images/Pac-man-{dir}.png";
                }
                else
                {
                    pacman.ImagemCaminho = "pack://siteoforigin:,,,/Images/pacmanbocafechada.png";
                }
            }
            else
            {
                Services.AudioController.Stop("waka");
                pacman.ImagemCaminho = "pack://siteoforigin:,,,/Images/pacmanbocafechada.png";
            }

            foreach (var ghost in _jogoModel.Fantasmas)
            {
                string current = ghost.ImagemCaminho;
                string baseName = current.Replace(" - movi.png", ".png");

                if (_animationToggle)
                {
                    ghost.ImagemCaminho = baseName.Replace(".png", " - movi.png");
                }
                else
                {
                    ghost.ImagemCaminho = baseName;
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
