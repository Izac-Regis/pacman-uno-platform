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
        private bool _isProcessingGameOver = false;
        private string _playerName = "PLAYER";

        public TelaJogo()
        {
            this.InitializeComponent();
            this.DataContext = new MenuViewModel();
            this.Loaded += TelaJogo_Loaded;

            _jogo = new JogoModel();
            _jogo.OnPacmanMoved += UpdatedPacmanPosition;
            _jogo.OnGameOver += OnGameOver;
            _jogo.OnGameWin += OnGameWin;
            _jogo.OnPontuacaoChanged += (pontuacao) =>
            {
                DispatcherQueue.TryEnqueue(() => ScoreText.Text = $"Score: {pontuacao}");
            };
            _jogo.OnComerFantasma += () => AudioController.TocarEfeito("Eating-The-Ghost.wav");
            _jogo.OnPontoRemovido += RemoverPontoVisual;

            _jogo.OnEatingStarted += () => AudioController.TocarAmbiente("Eating-The-Pac-dots.wav");
            _jogo.OnEatingStopped += () => AudioController.PararAmbiente();

            _jogo.OnComerSuperPonto += () =>
            {
                AudioController.TocarEfeito("Eating-The-Fruit.wav");
            };

            _jogo.OnFantasmasMoved += UpdatedGhostPosition;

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

                TextBox nameInput = new TextBox
                {
                    PlaceholderText = "Seu nome",
                    HorizontalAlignment = HorizontalAlignment.Stretch
                };

                ContentDialog nameDialog = new ContentDialog
                {
                    Title = "Bem-vindo!",
                    Content = new StackPanel
                    {
                        Children = {
                            new TextBlock { Text = "Por favor, digite seu nome antes de começar:", Margin = new Thickness(0, 0, 0, 10) },
                            nameInput
                        }
                    },
                    PrimaryButtonText = "Começar",
                    XamlRoot = this.XamlRoot
                };

                await nameDialog.ShowAsync();
                _playerName = string.IsNullOrWhiteSpace(nameInput.Text) ? "PLAYER" : nameInput.Text;

                DrawWalls();
                DrawPoints();
                DrawPacman();
                DrawGhosts();
                AudioController.TocarEfeito("Eating-The-Fruit.wav");
                AudioController.TocarSomFantasma("Ghost-Normal-Move.wav");
                _jogo.IniciarJogo();
            });
        }

        private void TelaJogo_KeyDown(object? sender, KeyRoutedEventArgs e)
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

        private void OnGameOver(bool venceu)
        {
            DispatcherQueue.TryEnqueue(async () =>
            {
                if (_isProcessingGameOver) return;
                _isProcessingGameOver = true;

                AudioController.PararAmbiente();
                AudioController.PararSomFantasma();
                AudioController.PararMusica();

                if (venceu)
                    AudioController.TocarEfeito("Eating-The-Fruit.wav");
                else
                    AudioController.TocarEfeito("Fail.wav");

                await ScoreService.SaveScoreAsync(_playerName, _jogo.Pontuacao);

                ContentDialog dialog = new ContentDialog
                {
                    Title = venceu ? "Você Venceu!" : "Game Over",
                    Content = $"Score final: {_jogo.Pontuacao}",
                    PrimaryButtonText = "Reiniciar",
                    CloseButtonText = "Sair",
                    XamlRoot = this.XamlRoot
                };

                var result = await dialog.ShowAsync();

                _isProcessingGameOver = false;

                if (result == ContentDialogResult.Primary)
                {
                    _jogo.IniciarJogo();
                    AudioController.TocarSomFantasma("Ghost-Normal-Move.wav");
                    DrawPoints();
                    DrawPacman();
                    DrawGhosts();
                    UpdateLivesUI(_jogo.Vidas);
                }
                else
                {
                    this.Frame.GoBack();
                }
            });
        }

        private void OnGameWin()
        {
            DispatcherQueue.TryEnqueue(async () =>
            {
                AudioController.PararAmbiente();
                AudioController.PararSomFantasma();
                AudioController.PararMusica();
                AudioController.TocarEfeito("Start-Music.wav");
                await ScoreService.SaveScoreAsync(_playerName, _jogo.Pontuacao);

                ContentDialog dialog = new ContentDialog
                {
                    Title = "You Win!",
                    Content = $"Congratulations! Final Score: {_jogo.Pontuacao}",
                    PrimaryButtonText = "Restart",
                    SecondaryButtonText = "Quit",
                    XamlRoot = this.XamlRoot
                };

                var result = await dialog.ShowAsync();

                if (result == ContentDialogResult.Primary)
                {
                    _jogo.IniciarJogo();
                    AudioController.TocarSomFantasma("Ghost-Normal-Move.wav");
                    DrawPoints();
                }
                else
                {
                    this.Frame.GoBack();
                }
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

        private void UpdatedGhostPosition()
        {
            DispatcherQueue.TryEnqueue(() =>
            {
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
            LivesText.Text = $"x {vidas}";
            if (vidas < 3 && vidas > 0)
            {
                AudioController.TocarEfeito("Fail.wav");
            }
        }

        protected override void OnNavigatedFrom(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            AudioController.PararAmbiente();
            AudioController.PararSomFantasma();
        }

        private void BtnBack_Click(object? sender, RoutedEventArgs e)
        {
            AudioController.TocarEfeito("Botao.wav");
            _jogo.GameRunning = false;
            AudioController.PararAmbiente();
            AudioController.PararSomFantasma();
            this.Frame.GoBack();
        }
    }
}

