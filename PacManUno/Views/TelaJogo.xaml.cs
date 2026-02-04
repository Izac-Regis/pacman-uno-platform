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
using PacManUno.ViewModels;
using Windows.System;

namespace PacManUno.Views
{
    public sealed partial class TelaJogo : Page
    {
        private JogoModel _jogo;
        private Image? _pacmanImage;
        private Dictionary<EntidadeModel, UIElement> _pontosVisuais = new Dictionary<EntidadeModel, UIElement>();
        private List<Image> _ghostImages = new List<Image>();
        private Dictionary<string, BitmapImage> _imageCache = new Dictionary<string, BitmapImage>();
        private const int BlockSize = 30;

        public TelaJogo()
        {
            this.InitializeComponent();
            this.DataContext = new MenuViewModel();
            this.Loaded += TelaJogo_Loaded;

            _jogo = new JogoModel();
            _jogo.OnPacmanMoved += UpdatedPacmanPosition;
            _jogo.OnGameOver += OnGameOver;
            _jogo.OnPontuacaoChanged += (pontuacao) =>
            {
                DispatcherQueue.TryEnqueue(() => ScoreText.Text = $"Score: {pontuacao}");
            };
            _jogo.OnComerFantasma += () => AudioController.PlayEffect("Eating-The-Ghost.wav");
            _jogo.OnComerPonto += () => AudioController.PlayEffect("Eating-The-Pac-dots.wav");
            _jogo.OnPontoRemovido += RemoverPontoVisual;
            _jogo.OnEatingStarted += () => AudioController.PlayAmbient("Eating-The-Pac-dots.wav");
            _jogo.OnEatingStopped += () => AudioController.StopAmbient();
            _jogo.OnVidasChanged += (vidas) => DispatcherQueue.TryEnqueue(() => UpdateLivesUI(vidas));
        }

        private void TelaJogo_Loaded(object? sender, RoutedEventArgs e)
        {
            
            var content = this.Content as FrameworkElement;
            if (content != null)
            {
                content.Focus(FocusState.Programmatic);
                content.KeyDown += TelaJogo_KeyDown;
            }

            
            DispatcherQueue.TryEnqueue(async () =>
            {
                
                await System.Threading.Tasks.Task.Delay(100);
                if (content != null) content.Focus(FocusState.Programmatic);

                DrawWalls();
                DrawPoints();
                DrawPacman();
                DrawGhosts();
                AudioController.PlayEffect("Eating-The-Fruit.wav");
                AudioController.PlayGhostSound("Ghost-Normal-Move.wav");
                _jogo.IniciarJogo();
            });
        }

        private void TelaJogo_KeyDown(object? sender, KeyRoutedEventArgs e)
        {
            if (!_jogo.GameRunning)
            {
                AudioController.PlayAmbient("Ghost-Normal-Move.wav");
            }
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
                AudioController.StopAmbient();
                AudioController.StopGhostSound();
                AudioController.StopMusic();
                AudioController.PlayEffect("Fail.wav");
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
                DrawPoints(); 
            });
        }

        private void DrawWalls()
        {
            foreach (var wall in _jogo.Paredes)
            {
                Rectangle rect = new Rectangle
                {
                    Width = BlockSize,
                    Height = BlockSize,
                    Fill = new SolidColorBrush(Microsoft.UI.Colors.Blue)
                };
                Canvas.SetLeft(rect, wall.X * BlockSize);
                Canvas.SetTop(rect, wall.Y * BlockSize);
                GameCanvas.Children.Add(rect);
            }
        }

        private void DrawPoints()
        {
            foreach (var p in _pontosVisuais.Values)
            {
                GameCanvas.Children.Remove(p);
            }
            _pontosVisuais.Clear();

            foreach (var ponto in _jogo.Pontos)
            {
                UIElement visual;
                if (ponto.Tipo == TipoEntidade.Ponto)
                {
                    visual = new Ellipse
                    {
                        Width = BlockSize / 4,
                        Height = BlockSize / 4,
                        Fill = new SolidColorBrush(Microsoft.UI.Colors.White)
                    };
                    Canvas.SetLeft(visual, (ponto.X * BlockSize) + (BlockSize / 2.5));
                    Canvas.SetTop(visual, (ponto.Y * BlockSize) + (BlockSize / 2.5));
                }
                else if (ponto.Tipo == TipoEntidade.SuperPonto)
                {
                    visual = new Ellipse
                    {
                        Width = 10,
                        Height = 10,
                        Fill = new SolidColorBrush(Microsoft.UI.Colors.White)
                    };
                    Canvas.SetLeft(visual, (ponto.X * BlockSize) + 5);
                    Canvas.SetTop(visual, (ponto.Y * BlockSize) + 5);
                }
                else continue;

                GameCanvas.Children.Add(visual);
                _pontosVisuais[ponto] = visual;
            }
        }

        private void RemoverPontoVisual(EntidadeModel ponto)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                if (_pontosVisuais.TryGetValue(ponto, out var visual))
                {
                    GameCanvas.Children.Remove(visual);
                    _pontosVisuais.Remove(ponto);
                }
            });
        }

        private void DrawPacman()
        {
            var pacman = _jogo.Pacman;

            if (_pacmanImage == null)
            {
                _pacmanImage = new Image
                {
                    Width = BlockSize,
                    Height = BlockSize
                };
                GameCanvas.Children.Add(_pacmanImage);
            }

            _pacmanImage.Source = GetCachedImage(pacman.ImagemCaminho);
            Canvas.SetLeft(_pacmanImage, pacman.X * BlockSize);
            Canvas.SetTop(_pacmanImage, pacman.Y * BlockSize);
        }

        private BitmapImage GetCachedImage(string path)
        {
            if (!_imageCache.TryGetValue(path, out var bitmap))
            {
                bitmap = new BitmapImage(new Uri(path));
                _imageCache[path] = bitmap;
            }
            return bitmap;
        }

        private void DrawGhosts()
        {
            var fantasmas = _jogo.Fantasmas;

            if (_ghostImages.Count != fantasmas.Count)
            {
                _ghostImages.Clear();
                foreach (var ghost in fantasmas)
                {
                    var img = new Image
                    {
                        Width = BlockSize,
                        Height = BlockSize
                    };
                    _ghostImages.Add(img);
                    GameCanvas.Children.Add(img);
                }
            }

            for (int i = 0; i < fantasmas.Count; i++)
            {
                var ghost = fantasmas[i];
                var img = _ghostImages[i];

                img.Source = GetCachedImage(ghost.ImagemCaminho);

                Canvas.SetLeft(img, ghost.X * BlockSize);
                Canvas.SetTop(img, ghost.Y * BlockSize);
            }
        }

        private void UpdatedPacmanPosition()
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                if (_pacmanImage != null)
                {
                    var pacman = _jogo.Pacman;
                    _pacmanImage.Source = GetCachedImage(pacman.ImagemCaminho);
                    Canvas.SetLeft(_pacmanImage, pacman.X * BlockSize);
                    Canvas.SetTop(_pacmanImage, pacman.Y * BlockSize);
                }

                var fantasmas = _jogo.Fantasmas;
                for (int i = 0; i < fantasmas.Count && i < _ghostImages.Count; i++)
                {
                    var ghost = fantasmas[i];
                    var img = _ghostImages[i];

                    img.Source = GetCachedImage(ghost.ImagemCaminho);

                    Canvas.SetLeft(img, ghost.X * BlockSize);
                    Canvas.SetTop(img, ghost.Y * BlockSize);
                }
            });
        }

        private void UpdateLivesUI(int vidas)
        {
            LivesPanel.Children.Clear();
            for (int i = 0; i < vidas; i++)
            {
                Image lifeIcon = new Image
                {
                    Source = GetCachedImage("ms-appx:///Assets/Pac-man-Direita.png"),
                    Width = 25,
                    Height = 25,
                    Margin = new Thickness(0, 0, 10, 0)
                };
                LivesPanel.Children.Add(lifeIcon);
            }
            if (vidas < 3 && vidas > 0)
            {
                AudioController.PlayEffect("Fail.wav");
            }
        }

        protected override void OnNavigatedFrom(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            AudioController.StopAmbient();
            AudioController.StopGhostSound();
        }

        private void BtnBack_Click(object? sender, RoutedEventArgs e)
        {
            _jogo.GameRunning = false;
            AudioController.StopAmbient();
            AudioController.StopGhostSound(); 
            this.Frame.GoBack();
        }
    }
}

