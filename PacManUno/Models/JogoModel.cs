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

        private readonly int[,] _mapa = new int[,]
        {
            { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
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
            { 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 }
        };

        public EntidadeModel Pacman { get; private set; } = null!;
        public List<EntidadeModel> Paredes { get; private set; } = null!;
        public List<EntidadeModel> Pontos { get; private set; } = null!;
        public List<EntidadeModel> Fantasmas { get; private set; } = null!;

        public event Action? OnPacmanMoved;
        public event Action<string>? OnPontuacaoChanged;
        public event Action? OnGameOver;
        public event Action? OnComerPonto;
        public event Action? OnComerSuperPonto;
        public event Action? OnComerFantasma;
        public event Action<EntidadeModel>? OnPontoRemovido;
        public event Action? OnPacmanMovedSuccessfully;
        public event Action? OnPacmanStopped;
        public event Action? OnEatingStarted;
        public event Action? OnEatingStopped;
        public event Action<int>? OnVidasChanged;

        public string ProximaDirecao { get; set; } = string.Empty;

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
                Fantasmas.Add(new EntidadeModel
                {
                    Tipo = TipoEntidade.Fantasma,
                    X = 9 + (i % 3),
                    Y = 9,
                    ImagemCaminho = $"ms-appx:///Assets/Images/pixel-ghost-{colors[i]}.png"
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
                }
            }
        }

        public void IniciarJogo()
        {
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
            ProcessarMovimento();
        }

        public void ProcessarMovimento()
        {
            if (Pacman == null) return;

            bool moveu = MoverEntidade(Pacman, ProximaDirecao);
            if (moveu)
            {
                OnPacmanMovedSuccessfully?.Invoke();
            }
            else if (!string.IsNullOrEmpty(ProximaDirecao))
            {
                OnPacmanStopped?.Invoke();
            }

            bool comeu = CheckCollisions();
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
                if (rng.NextDouble() > 0.6)
                {
                    MoverEntidade(ghost, dirs[rng.Next(dirs.Length)]);
                }
            }

            CheckCollisions();
            OnPacmanMoved?.Invoke();
        }

        private bool MoverEntidade(EntidadeModel ent, string direcao)
        {
            if (string.IsNullOrEmpty(direcao)) return false;
            int dx = 0, dy = 0;
            switch (direcao)
            {
                case "Cima":
                    dy = -1;
                    if (ent.Tipo == TipoEntidade.Pacman) ent.ImagemCaminho = "ms-appx:///Assets/Images/Pac-man-Cima.png";
                    break;
                case "Baixo":
                    dy = 1;
                    if (ent.Tipo == TipoEntidade.Pacman) ent.ImagemCaminho = "ms-appx:///Assets/Images/Pac-man-Baixo.png";
                    break;
                case "Esquerda":
                    dx = -1;
                    if (ent.Tipo == TipoEntidade.Pacman) ent.ImagemCaminho = "ms-appx:///Assets/Images/Pac-man-Esquerda.png";
                    break;
                case "Direita":
                    dx = 1;
                    if (ent.Tipo == TipoEntidade.Pacman) ent.ImagemCaminho = "ms-appx:///Assets/Images/Pac-man-Direita.png";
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
                return true;
            }
            return false;
        }

        private bool CheckCollisions()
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
                    OnComerSuperPonto?.Invoke();
                else
                    OnComerPonto?.Invoke();
            }

            if (Fantasmas.Exists(g => g.X == Pacman.X && g.Y == Pacman.Y))
            {
                OnComerFantasma?.Invoke();
                PerderVida();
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
                GameRunning = false;
                _gameTimer.Stop();
                OnGameOver?.Invoke();
            }
            else
            {
                Pacman.X = 10;
                Pacman.Y = 16;
                Pacman.ImagemCaminho = "ms-appx:///Assets/Images/pacmanbocafechada.png";

                var colors = new[] { "red", "blue", "pink", "orange" };
                for (int i = 0; i < Fantasmas.Count; i++)
                {
                    Fantasmas[i].X = 9 + (i % 3);
                    Fantasmas[i].Y = 9;
                    Fantasmas[i].ImagemCaminho = $"ms-appx:///Assets/Images/pixel-ghost-{colors[i]}.png";
                }
            }
        }

        public void AdicionarPontos(int pontos)
        {
            Pontuacao += pontos;
            OnPontuacaoChanged?.Invoke(Pontuacao.ToString());
        }
    }
}

