using System;
using System.Collections.Generic;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using PacManUno.Models;
using PacManUno.Services;
using Windows.System;

namespace PacManUno.Views
{
    public sealed partial class TelaJogo : Page
    {
        private JogoModel _jogo;
        private Image _pacmanImage;
        private List<UIElement> _pontosVisuais = new List<UIElement>();
        private List<Image> _ghostImages = new List<Image>();

        public TelaJogo()
        {
            this.InitializeComponent();
            this.Loaded += TelaJogo_Loaded;

            _jogo = new JogoModel();
            _jogo.OnPacmanMoved += UpdatedPacmanPosition;
            _jogo.OnGameOver += OnGameOver;
            _jogo.OnPontuacaoChanged += (pontuacao) =>
            {
                DispatcherQueue.TryEnqueue(() => ScoreText.Text = $"Score: {pontuacao}");
            };

            DrawWalls();
            DrawPoints();
            DrawPacman();
            DrawGhosts();
            _jogo.IniciarJogo();
        }

        private void TelaJogo_Loaded(object sender, RoutedEventArgs e)
        {
            // Set focus to capture keyboard events
            var content = this.Content as FrameworkElement;
            if (content != null)
            {
                content.Focus(FocusState.Programmatic);
                content.KeyDown += TelaJogo_KeyDown;
            }
        }

        private void TelaJogo_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            switch (e.Key)
            {
                case VirtualKey.Up:
                    _jogo.DefinirDirecao("Cima");
                    e.Handled = true;
                    break;
                case VirtualKey.Down:
                    _jogo.DefinirDirecao("Baixo");
                    e.Handled = true;
                    break;
                case VirtualKey.Left:
                    _jogo.DefinirDirecao("Esquerda");
                    e.Handled = true;
                    break;
                case VirtualKey.Right:
                    _jogo.DefinirDirecao("Direita");
                    e.Handled = true;
                    break;
            }
        }

        private void OnGameOver()
        {
            DispatcherQueue.TryEnqueue(async () =>
            {
                AudioController.PlayEffect("death.wav");
                await ScoreService.SaveScoreAsync("PLAYER", _jogo.Pontuacao);

                ContentDialog dialog = new ContentDialog
                {
                    Title = "Game Over",
                    Content = $"Score: {_jogo.Pontuacao}",
                    CloseButtonText = "Restart",
                    XamlRoot = this.XamlRoot
                };

                await dialog.ShowAsync();

                _jogo.IniciarJogo();
                DrawPoints(); // Reset points visuals
            });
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
                    Fill = new SolidColorBrush(Microsoft.UI.Colors.Blue)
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
                        Fill = new SolidColorBrush(Microsoft.UI.Colors.White)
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
                        Fill = new SolidColorBrush(Microsoft.UI.Colors.White)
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

            var novaImagem = new Uri(pacman.ImagemCaminho);
            if (_pacmanImage.Source == null || ((BitmapImage)_pacmanImage.Source).UriSource != novaImagem)
            {
                _pacmanImage.Source = new BitmapImage(novaImagem);
            }

            Canvas.SetLeft(_pacmanImage, pacman.X * blockSize);
            Canvas.SetTop(_pacmanImage, pacman.Y * blockSize);
        }

        private void DrawGhosts()
        {
            int blockSize = 20;
            var fantasmas = _jogo.Fantasmas;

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

                var novaImagem = new Uri(ghost.ImagemCaminho);
                if (img.Source == null || ((BitmapImage)img.Source).UriSource != novaImagem)
                {
                    img.Source = new BitmapImage(novaImagem);
                }

                Canvas.SetLeft(img, ghost.X * blockSize);
                Canvas.SetTop(img, ghost.Y * blockSize);
            }
        }

        private void UpdatedPacmanPosition()
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                DrawPacman();
                DrawGhosts();
                if (_jogo.Pontos.Count < _pontosVisuais.Count)
                {
                    AudioController.PlayEffect("chomp.wav");
                    DrawPoints();
                }
            });
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            _jogo.GameRunning = false;
            this.Frame.GoBack();
        }
    }
}
