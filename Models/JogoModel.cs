using System;
using System.Collections.Generic;
using System.Timers;

namespace PacMan.Models
{
    public class JogoModel
    {
        private System.Timers.Timer _gameTimer;
        public int Pontuacao { get; private set; }
        public int Vidas { get; private set; }
        public bool GameRunning { get; private set; }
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

        public EntidadeModel Pacman { get; private set; }
        public List<EntidadeModel> Paredes { get; private set; }
        public List<EntidadeModel> Pontos { get; private set; }
        public List<EntidadeModel> Fantasmas { get; private set; }

        public event Action OnPacmanMoved;
        public event Action<string> OnPontuacaoChanged;
        public event Action OnGameOver;
        public event Action OnComerPonto;

        public string ProximaDirecao { get; set; }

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



            Pacman = new EntidadeModel { Tipo = TipoEntidade.Pacman, X = 10, Y = 16, ImagemCaminho = "pack://siteoforigin:,,,/Images/Pac-man-Direita.png" };

            var colors = new[] { "red", "blue", "pink", "orange" };
            for (int i = 0; i < 4; i++)
            {
                Fantasmas.Add(new EntidadeModel
                {
                    Tipo = TipoEntidade.Fantasma,
                    X = 9 + (i % 3),
                    Y = 9,
                    ImagemCaminho = $"pack://siteoforigin:,,,/Images/pixel-ghost-{colors[i]}.png"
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
        }

        private void GameLoop(object sender, ElapsedEventArgs e)
        {
            if (!GameRunning) return;
            ProcessarMovimento();
        }

        public void ProcessarMovimento()
        {
            if (Pacman == null) return;

            MoverEntidade(Pacman, ProximaDirecao);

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

        private void MoverEntidade(EntidadeModel ent, string direcao)
        {
            int dx = 0, dy = 0;
            switch (direcao)
            {
                case "Cima":
                    dy = -1;
                    if (ent.Tipo == TipoEntidade.Pacman) ent.ImagemCaminho = "pack://siteoforigin:,,,/Images/Pac-man-Cima.png";
                    break;
                case "Baixo":
                    dy = 1;
                    if (ent.Tipo == TipoEntidade.Pacman) ent.ImagemCaminho = "pack://siteoforigin:,,,/Images/Pac-man-Baixo.png";
                    break;
                case "Esquerda":
                    dx = -1;
                    if (ent.Tipo == TipoEntidade.Pacman) ent.ImagemCaminho = "pack://siteoforigin:,,,/Images/Pac-man-Esquerda.png";
                    break;
                case "Direita":
                    dx = 1;
                    if (ent.Tipo == TipoEntidade.Pacman) ent.ImagemCaminho = "pack://siteoforigin:,,,/Images/Pac-man-Direita.png";
                    break;
            }

            int nx = ent.X + dx;
            int ny = ent.Y + dy;

            if (!Paredes.Exists(p => p.X == nx && p.Y == ny))
            {
                ent.X = nx;
                ent.Y = ny;
            }
        }

        private void CheckCollisions()
        {
            var ponto = Pontos.Find(p => p.X == Pacman.X && p.Y == Pacman.Y);
            if (ponto != null)
            {
                Pontos.Remove(ponto);
                int pointsToAdd = ponto.Tipo == TipoEntidade.SuperPonto ? 50 : 10;
                AdicionarPontos(pointsToAdd);
                OnComerPonto?.Invoke();
            }

            if (Fantasmas.Exists(g => g.X == Pacman.X && g.Y == Pacman.Y))
            {
                PerderVida();
            }
        }

        public void PerderVida()
        {
            if (Vidas > 0)
                Vidas--;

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
                Pacman.ImagemCaminho = "pack://siteoforigin:,,,/Images/pacmanbocafechada.png";

                var colors = new[] { "red", "blue", "pink", "orange" };
                for (int i = 0; i < Fantasmas.Count; i++)
                {
                    Fantasmas[i].X = 9 + (i % 3);
                    Fantasmas[i].Y = 9;
                    Fantasmas[i].ImagemCaminho = $"pack://siteoforigin:,,,/Images/pixel-ghost-{colors[i]}.png";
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
