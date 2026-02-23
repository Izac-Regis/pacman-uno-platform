using System;
using System.Collections.Generic;
using System.Timers;

namespace PacManUno.Models
{
    public class JogoModel
    {
        private System.Timers.Timer _gameTimer = null!;
        public int Pontuacao { get; private set; }
        public int Vidas { get; private set; }
        public bool GameRunning { get; set; }
        public int MaxX { get; private set; }
        public int MaxY { get; private set; }
        private bool _superPilulaAtiva = false;
        private double _tempoSuperPilula = 0;
        private const double DuracaoSuperPilula = 7000;


        private readonly int[,] _mapa = new int[,]
        {
            { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 2, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 2, 1 },
            { 1, 0, 1, 1, 1, 0, 1, 1, 1, 0, 1, 0, 1, 1, 1, 0, 1, 1, 1, 0, 1 },
            { 1, 0, 1, 1, 1, 0, 1, 1, 1, 0, 1, 0, 1, 1, 1, 0, 1, 1, 1, 0, 1 },
            { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
            { 1, 0, 1, 1, 1, 0, 1, 0, 1, 1, 1, 1, 1, 0, 1, 0, 1, 1, 1, 0, 1 },
            { 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1 },
            { 1, 1, 1, 1, 1, 0, 1, 1, 1, 9, 1, 9, 1, 1, 1, 0, 1, 1, 1, 1, 1 },
            { 9, 9, 9, 9, 1, 0, 1, 9, 9, 9, 9, 9, 9, 9, 1, 0, 1, 9, 9, 9, 9 },
            { 1, 1, 1, 1, 1, 0, 1, 9, 1, 1, 9, 1, 1, 9, 1, 0, 1, 1, 1, 1, 1 },
            { 0, 0, 0, 0, 0, 0, 0, 9, 1, 9, 9, 9, 1, 9, 0, 0, 0, 0, 0, 0, 0 },
            { 1, 1, 1, 1, 1, 0, 1, 9, 1, 1, 1, 1, 1, 9, 1, 0, 1, 1, 1, 1, 1 },
            { 9, 9, 9, 9, 1, 0, 1, 9, 9, 9, 9, 9, 9, 9, 1, 0, 1, 9, 9, 9, 9 },
            { 1, 1, 1, 1, 1, 0, 1, 0, 1, 1, 1, 1, 1, 0, 1, 0, 1, 1, 1, 1, 1 },
            { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
            { 1, 0, 1, 1, 1, 0, 1, 1, 1, 0, 1, 0, 1, 1, 1, 0, 1, 1, 1, 0, 1 },
            { 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 1 },
            { 1, 1, 1, 0, 1, 0, 1, 0, 1, 1, 1, 1, 1, 0, 1, 0, 1, 0, 1, 1, 1 },
            { 1, 2, 0, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 0, 2, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 }
        };

        public EntidadeModel Pacman { get; private set; } = null!;
        public List<EntidadeModel> Paredes { get; private set; } = null!;
        public List<EntidadeModel> Pontos { get; private set; } = null!;
        public List<EntidadeModel> Fantasmas { get; private set; } = null!;

        public event Action? OnPacmanMoved;
        public event Action<string>? OnPontuacaoChanged;
        public event Action<bool>? OnGameOver;
        public event Action? OnComerPonto;
        public event Action? OnComerSuperPonto;
        public event Action? OnComerFantasma;
        public event Action<EntidadeModel>? OnPontoRemovido;
        public event Action? OnPacmanMovedSuccessfully;
        public event Action? OnPacmanStopped;
        public event Action? OnEatingStarted;
        public event Action? OnEatingStopped;
        public event Action<int>? OnVidasChanged;
        public event Action? OnFantasmasMoved;
        public event Action? OnGameWin;

        public string ProximaDirecao { get; set; } = string.Empty;
        public string DirecaoAtual { get; set; } = string.Empty;

        public void DefinirDirecao(string direcao)
        {
            ProximaDirecao = direcao;
        }

        public JogoModel()
        {
            MaxY = _mapa.GetLength(0);
            MaxX = _mapa.GetLength(1);

            Paredes = new List<EntidadeModel>();
            Pontos = new List<EntidadeModel>();
            Fantasmas = new List<EntidadeModel>();

            InicializarMapa();

            Pacman = new EntidadeModel { Tipo = TipoEntidade.Pacman, X = 10, Y = 16, ImagemCaminho = "ms-appx:///Assets/Images/Pac-man-Direita.png" };

            var colors = new[] { "red", "blue", "pink", "orange" };
            for (int i = 0; i < 4; i++)
            {
                var colorPath = $"ms-appx:///Assets/Images/pixel-ghost-{colors[i]}.png";
                Fantasmas.Add(new EntidadeModel
                {
                    Tipo = TipoEntidade.Fantasma,
                    X = 9 + (i % 3),
                    Y = 8,
                    ImagemCaminho = colorPath,
                    CorOriginal = colorPath
                });
            }

            _gameTimer = new System.Timers.Timer(200);
            _gameTimer.Elapsed += GameLoop;
        }

        private void InicializarMapa()
        {
            Paredes.Clear();
            Pontos.Clear();

            for (int y = 0; y < MaxY; y++)
            {
                for (int x = 0; x < MaxX; x++)
                {
                    int valor = _mapa[y, x];
                    if (valor == 1)
                    {
                        Paredes.Add(new EntidadeModel { Tipo = TipoEntidade.Parede, X = x, Y = y });
                    }
                    else if (valor == 0)
                    {
                        Pontos.Add(new EntidadeModel { Tipo = TipoEntidade.Ponto, X = x, Y = y });
                    }
                    else if (valor == 2)
                    {
                        Pontos.Add(new EntidadeModel { Tipo = TipoEntidade.SuperPonto, X = x, Y = y });
                    }
                }
            }
        }

        public void IniciarJogo()
        {
            _superPilulaAtiva = false;
            _tempoSuperPilula = 0;
            ResetGhostImages();

            InicializarMapa();

            Pacman.X = 10;
            Pacman.Y = 16;
            Pacman.ImagemCaminho = "ms-appx:///Assets/Images/pacmanbocafechada.png";

            var colors = new[] { "red", "blue", "pink", "orange" };
            for (int i = 0; i < Fantasmas.Count; i++)
            {
                Fantasmas[i].X = 9 + (i % 3);
                Fantasmas[i].Y = 8;
                Fantasmas[i].DirecaoAtual = string.Empty;
                Fantasmas[i].ImagemCaminho = $"ms-appx:///Assets/Images/pixel-ghost-{colors[i]}.png";
            }

            Pontuacao = 0;
            Vidas = 3;
            GameRunning = true;
            _gameTimer.Start();
            ProximaDirecao = "Direita";
            OnVidasChanged?.Invoke(Vidas);
        }

        private void GameLoop(object? sender, ElapsedEventArgs e)
        {
            if (!GameRunning) return;

            if (_superPilulaAtiva)
            {
                _tempoSuperPilula -= 200;
                if (_tempoSuperPilula <= 0)
                {
                    _superPilulaAtiva = false;
                    ResetGhostImages();
                }
            }

            Services.AudioController.RepetirSomFantasma();

            ProcessarMovimento();
        }

        public void ProcessarMovimento()
        {
            if (Pacman == null) return;

            bool moveu = false;

            if (!string.IsNullOrEmpty(ProximaDirecao))
            {
                moveu = MoverEntidade(Pacman, ProximaDirecao, true);
                if (moveu)
                {
                    DirecaoAtual = ProximaDirecao;
                }
            }

            if (!moveu && !string.IsNullOrEmpty(DirecaoAtual))
            {
                moveu = MoverEntidade(Pacman, DirecaoAtual, false);
            }

            if (moveu)
            {
                OnPacmanMovedSuccessfully?.Invoke();
            }
            else if (!string.IsNullOrEmpty(ProximaDirecao) || !string.IsNullOrEmpty(DirecaoAtual))
            {
                OnPacmanStopped?.Invoke();
            }

            bool comeu = ChecarColisoes();
            if (comeu)
            {
                OnEatingStarted?.Invoke();
            }
            else
            {
                OnEatingStopped?.Invoke();
            }

            var rng = new Random();
            string[] dirs = { "Cima", "Baixo", "Esquerda", "Direita" };
            foreach (var ghost in Fantasmas)
            {
                if (ghost.IsScared && ghost.ScaredUntil.HasValue && DateTime.Now >= ghost.ScaredUntil.Value)
                {
                    ghost.IsScared = false;
                    if (ghost.CorOriginal != null)
                    {
                        ghost.ImagemCaminho = ghost.CorOriginal;
                    }
                }

                if (ghost.IsDead)
                {
                    if (ghost.DeadUntil.HasValue && DateTime.Now >= ghost.DeadUntil.Value)
                    {
                        ghost.IsDead = false;
                        ghost.X = 10;
                        ghost.Y = 8;
                        ghost.DirecaoAtual = string.Empty;
                        if (ghost.CorOriginal != null)
                        {
                            ghost.ImagemCaminho = ghost.CorOriginal;
                        }
                    }
                    continue;
                }

                var direcoesPossiveis = new List<string>();
                foreach (var d in dirs)
                {
                    int nx = ghost.X, ny = ghost.Y;
                    if (d == "Cima") ny--;
                    else if (d == "Baixo") ny++;
                    else if (d == "Esquerda") nx--;
                    else if (d == "Direita") nx++;

                    if (nx < 0) nx = MaxX - 1;
                    else if (nx >= MaxX) nx = 0;

                    if (!Paredes.Exists(p => p.X == nx && p.Y == ny))
                        direcoesPossiveis.Add(d);
                }

                if (direcoesPossiveis.Count > 0)
                {
                    string direcaoOposta = "";
                    if (ghost.DirecaoAtual == "Cima") direcaoOposta = "Baixo";
                    else if (ghost.DirecaoAtual == "Baixo") direcaoOposta = "Cima";
                    else if (ghost.DirecaoAtual == "Esquerda") direcaoOposta = "Direita";
                    else if (ghost.DirecaoAtual == "Direita") direcaoOposta = "Esquerda";

                    if (direcoesPossiveis.Count > 1 && !string.IsNullOrEmpty(direcaoOposta))
                        direcoesPossiveis.Remove(direcaoOposta);

                    if (string.IsNullOrEmpty(ghost.DirecaoAtual) ||
                        !direcoesPossiveis.Contains(ghost.DirecaoAtual) ||
                        direcoesPossiveis.Count > 1)
                    {
                        ghost.DirecaoAtual = direcoesPossiveis[rng.Next(direcoesPossiveis.Count)];
                    }

                    MoverEntidade(ghost, ghost.DirecaoAtual);
                }
            }

            ChecarColisoes();
            OnFantasmasMoved?.Invoke();
            OnPacmanMoved?.Invoke();
        }

        private bool MoverEntidade(EntidadeModel ent, string direcao, bool isProximaDirecao = false)
        {
            if (string.IsNullOrEmpty(direcao)) return false;
            int dx = 0, dy = 0;
            switch (direcao)
            {
                case "Cima":
                    dy = -1;
                    break;
                case "Baixo":
                    dy = 1;
                    break;
                case "Esquerda":
                    dx = -1;
                    break;
                case "Direita":
                    dx = 1;
                    break;
            }

            int nx = ent.X + dx;
            int ny = ent.Y + dy;


            if (nx < 0) nx = MaxX - 1;
            else if (nx >= MaxX) nx = 0;

            if (!Paredes.Exists(p => p.X == nx && p.Y == ny))
            {
                ent.X = nx;
                ent.Y = ny;

                if (ent.Tipo == TipoEntidade.Pacman)
                {
                    switch (direcao)
                    {
                        case "Cima": ent.ImagemCaminho = "ms-appx:///Assets/Images/Pac-man-Cima.png"; break;
                        case "Baixo": ent.ImagemCaminho = "ms-appx:///Assets/Images/Pac-man-Baixo.png"; break;
                        case "Esquerda": ent.ImagemCaminho = "ms-appx:///Assets/Images/Pac-man-Esquerda.png"; break;
                        case "Direita": ent.ImagemCaminho = "ms-appx:///Assets/Images/Pac-man-Direita.png"; break;
                    }
                }

                return true;
            }
            return false;
        }

        private void AtivarModoAssustado()
        {
            var tempoAssustado = DateTime.Now.AddSeconds(10);
            foreach (var ghost in Fantasmas)
            {
                if (!ghost.IsDead)
                {
                    ghost.IsScared = true;
                    ghost.ScaredUntil = tempoAssustado;
                    ghost.ImagemCaminho = "ms-appx:///Assets/Images/pixel-ghost-blue.png";
                }
            }
        }

        private bool ChecarColisoes()
        {
            bool comeu = false;
            var ponto = Pontos.Find(p => p.X == Pacman.X && p.Y == Pacman.Y);
            if (ponto != null)
            {
                comeu = true;
                Pontos.Remove(ponto);
                OnPontoRemovido?.Invoke(ponto);
                int pointsToAdd = ponto.Tipo == TipoEntidade.SuperPonto ? 50 : 10;
                AdicionarPontos(pointsToAdd);
                if (ponto.Tipo == TipoEntidade.SuperPonto)
                {
                    OnComerSuperPonto?.Invoke();
                    _superPilulaAtiva = true;
                    _tempoSuperPilula = DuracaoSuperPilula;
                    SetGhostsVulnerable();
                }
                else
                    OnComerPonto?.Invoke();

                if (Pontos.Count == 0)
                {
                    GameRunning = false;
                    _gameTimer.Stop();
                    OnGameWin?.Invoke();
                    return comeu;
                }
            }

            var ghost = Fantasmas.Find(g => g.X == Pacman.X && g.Y == Pacman.Y);
            if (ghost != null)
            {
                if (_superPilulaAtiva)
                {
                    OnComerFantasma?.Invoke();
                    RespawnGhost(ghost);
                    AdicionarPontos(200);
                }
                else
                {
                    OnComerFantasma?.Invoke();
                    PerderVida();
                    return false;
                }
            }

            if (Pontos.Count == 0)
            {
                FinalizarJogo(true);
            }

            return comeu;
        }

        public void PerderVida()
        {
            if (Vidas > 0)
                Vidas--;

            OnVidasChanged?.Invoke(Vidas);

            if (Vidas == 0)
            {
                FinalizarJogo(false);
            }
            else
            {
                Pacman.X = 10;
                Pacman.Y = 16;
                Pacman.ImagemCaminho = "ms-appx:///Assets/Images/pacmanbocafechada.png";

                for (int i = 0; i < Fantasmas.Count; i++)
                {
                    Fantasmas[i].X = 9 + (i % 3);
                    Fantasmas[i].Y = 8;
                    Fantasmas[i].IsScared = false;
                    Fantasmas[i].IsDead = false;
                    Fantasmas[i].DirecaoAtual = string.Empty;
                    if (Fantasmas[i].CorOriginal != null)
                    {
                        Fantasmas[i].ImagemCaminho = Fantasmas[i].CorOriginal!;
                    }
                }
            }
        }

        public void AdicionarPontos(int pontos)
        {
            Pontuacao += pontos;
            OnPontuacaoChanged?.Invoke(Pontuacao.ToString());
        }

        private void FinalizarJogo(bool venceu)
        {
            GameRunning = false;
            _gameTimer.Stop();
            OnGameOver?.Invoke(venceu);
        }

        private void SetGhostsVulnerable()
        {
            foreach (var ghost in Fantasmas)
            {
                ghost.ImagemCaminho = "ms-appx:///Assets/Images/pixel-ghost-blue.png";
            }
        }

        private void ResetGhostImages()
        {
            var colors = new[] { "red", "blue", "pink", "orange" };
            for (int i = 0; i < Fantasmas.Count; i++)
            {
                Fantasmas[i].ImagemCaminho = $"ms-appx:///Assets/Images/pixel-ghost-{colors[i % colors.Length]}.png";
            }
        }

        private void RespawnGhost(EntidadeModel ghost)
        {
            ghost.X = 10;
            ghost.Y = 8;
            ghost.DirecaoAtual = string.Empty;

            int index = Fantasmas.IndexOf(ghost);
            var colors = new[] { "red", "blue", "pink", "orange" };
            if (index >= 0)
            {
                ghost.ImagemCaminho = $"ms-appx:///Assets/Images/pixel-ghost-{colors[index % colors.Length]}.png";
            }
        }
    }
}

