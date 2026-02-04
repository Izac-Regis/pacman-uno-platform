using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using PacMan.Models;
using System;

namespace PacMan.Views
{
    public partial class TelaJogo : UserControl
    {
        private JogoModel _jogo;
        private Image? _pacmanImage;
        private System.Collections.Generic.List<UIElement> _pontosVisuais = new System.Collections.Generic.List<UIElement>();

        public TelaJogo()
        {
            InitializeComponent();
            this.Focusable = true;
            this.Loaded += (s, e) => this.Focus();
            this.MouseDown += (s, e) => this.Focus();
            this.KeyDown += TelaJogo_KeyDown;

            _jogo = new JogoModel();
            _jogo.OnPacmanMoved += UpdatedPacmanPosition;
            _jogo.OnGameOver += () =>
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"Game Over! Score: {_jogo.Pontuacao}");
                    _jogo.IniciarJogo();
                });
            };

            _jogo.OnGameOver += () =>
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"Game Over! Score: {_jogo.Pontuacao}");
                    _jogo.IniciarJogo();
                });
            };

            _jogo.OnPontuacaoChanged += (pontuacao) =>
            {
                Dispatcher.Invoke(() => ScoreText.Text = $"Score: {pontuacao}");
            };

            DrawWalls();
            DrawPoints();
            DrawPacman();
            DrawGhosts();
            _jogo.IniciarJogo();
        }

        private void TelaJogo_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case System.Windows.Input.Key.Up:
                    _jogo.DefinirDirecao("Cima");
                    e.Handled = true;
                    break;
                case System.Windows.Input.Key.Down:
                    _jogo.DefinirDirecao("Baixo");
                    e.Handled = true;
                    break;
                case System.Windows.Input.Key.Left:
                    _jogo.DefinirDirecao("Esquerda");
                    e.Handled = true;
                    break;
                case System.Windows.Input.Key.Right:
                    _jogo.DefinirDirecao("Direita");
                    e.Handled = true;
                    break;
            }
        }

        private void DrawWalls()
        {
            int blockSize = 20;
            foreach (var wall in _jogo.Paredes)
            {
                Rectangle rect = new Rectangle
                {
                    Width = blockSize,
                    Height = blockSize,
                    Fill = Brushes.Blue
                };
                Canvas.SetLeft(rect, wall.X * blockSize);
                Canvas.SetTop(rect, wall.Y * blockSize);
                GameCanvas.Children.Add(rect);
            }
        }

        private void DrawPoints()
        {
            foreach (var p in _pontosVisuais)
            {
                GameCanvas.Children.Remove(p);
            }
            _pontosVisuais.Clear();

            int blockSize = 20;
            foreach (var ponto in _jogo.Pontos)
            {
                if (ponto.Tipo == TipoEntidade.Ponto)
                {
                    Rectangle dot = new Rectangle
                    {
                        Width = 4,
                        Height = 4,
                        Fill = Brushes.White
                    };
                    Canvas.SetLeft(dot, (ponto.X * blockSize) + 8);
                    Canvas.SetTop(dot, (ponto.Y * blockSize) + 8);
                    GameCanvas.Children.Add(dot);
                    _pontosVisuais.Add(dot);
                }
                else if (ponto.Tipo == TipoEntidade.SuperPonto)
                {
                    Ellipse superDot = new Ellipse
                    {
                        Width = 10,
                        Height = 10,
                        Fill = Brushes.White
                    };
                    Canvas.SetLeft(superDot, (ponto.X * blockSize) + 5);
                    Canvas.SetTop(superDot, (ponto.Y * blockSize) + 5);
                    GameCanvas.Children.Add(superDot);
                    _pontosVisuais.Add(superDot);
                }
            }
        }

        private void DrawPacman()
        {
            int blockSize = 20;
            var pacman = _jogo.Pacman;

            if (_pacmanImage == null)
            {
                _pacmanImage = new Image
                {
                    Width = blockSize,
                    Height = blockSize
                };
                GameCanvas.Children.Add(_pacmanImage);
            }

            var novaImagem = new Uri(pacman.ImagemCaminho, UriKind.Absolute);
            if (_pacmanImage.Source == null || ((System.Windows.Media.Imaging.BitmapImage)_pacmanImage.Source).UriSource != novaImagem)
            {
                _pacmanImage.Source = new System.Windows.Media.Imaging.BitmapImage(novaImagem);
            }

            Canvas.SetLeft(_pacmanImage, pacman.X * blockSize);
            Canvas.SetTop(_pacmanImage, pacman.Y * blockSize);
        }

        private System.Collections.Generic.List<Image> _ghostImages = new System.Collections.Generic.List<Image>();

        private void DrawGhosts()
        {
            int blockSize = 20;
            var fantasmas = _jogo.Fantasmas;

            // Initialize ghost images if needed
            if (_ghostImages.Count != fantasmas.Count)
            {
                _ghostImages.Clear();
                foreach (var ghost in fantasmas)
                {
                    var img = new Image
                    {
                        Width = blockSize,
                        Height = blockSize
                    };
                    _ghostImages.Add(img);
                    GameCanvas.Children.Add(img);
                }
            }

            for (int i = 0; i < fantasmas.Count; i++)
            {
                var ghost = fantasmas[i];
                var img = _ghostImages[i];

                var novaImagem = new Uri(ghost.ImagemCaminho, UriKind.Absolute);
                if (img.Source == null || ((System.Windows.Media.Imaging.BitmapImage)img.Source).UriSource != novaImagem)
                {
                    img.Source = new System.Windows.Media.Imaging.BitmapImage(novaImagem);
                }

                Canvas.SetLeft(img, ghost.X * blockSize);
                Canvas.SetTop(img, ghost.Y * blockSize);
            }
        }

        private void UpdatedPacmanPosition()
        {
            Dispatcher.Invoke(() =>
            {
                DrawPacman();
                DrawGhosts();
            });
        }
    }
}
