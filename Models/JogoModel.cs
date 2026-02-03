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
        public int MaxX { get; private set; } = 20;
        public int MaxY { get; private set; } = 20;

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
            Pacman = new EntidadeModel { Tipo = TipoEntidade.Pacman, X = 10, Y = 10, ImagemCaminho = "pack://siteoforigin:,,,/Images/pacmanbocafechada.png" };
            Paredes = new List<EntidadeModel>();
            Pontos = new List<EntidadeModel>();
            Fantasmas = new List<EntidadeModel>();

            var colors = new[] { "red", "blue", "pink", "orange" };
            for(int i = 0; i < 4; i++)
            {
                Fantasmas.Add(new EntidadeModel 
                { 
                    Tipo = TipoEntidade.Fantasma, 
                    X = 9 + i, 
                    Y = 9,
                    ImagemCaminho = $"pack://siteoforigin:,,,/Images/pixel-ghost-{colors[i]}.png"
                });
            }

            for (int x = 0; x < MaxX; x++)
            {
                Paredes.Add(new EntidadeModel { Tipo = TipoEntidade.Parede, X = x, Y = 0 });
                Paredes.Add(new EntidadeModel { Tipo = TipoEntidade.Parede, X = x, Y = MaxY - 1 });
            }
            for (int y = 0; y < MaxY; y++)
            {
                Paredes.Add(new EntidadeModel { Tipo = TipoEntidade.Parede, X = 0, Y = y });
                Paredes.Add(new EntidadeModel { Tipo = TipoEntidade.Parede, X = MaxX - 1, Y = y });
            }
            
            var rng = new Random();
            for(int i=0; i<30; i++)
            {
                 Pontos.Add(new EntidadeModel { Tipo = TipoEntidade.Ponto, X = rng.Next(1, MaxX-1), Y = rng.Next(1, MaxY-1) });
            }
            _gameTimer = new System.Timers.Timer(200); 
            _gameTimer.Elapsed += GameLoop;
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
            foreach(var ghost in Fantasmas)
            {
                 if(rng.NextDouble() > 0.6)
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
                case "Cima": dy = -1; break;
                case "Baixo": dy = 1; break;
                case "Esquerda": dx = -1; break;
                case "Direita": dx = 1; break;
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
                AdicionarPontos(10);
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
                Pacman.Y = 10;
                Pacman.ImagemCaminho = "pack://siteoforigin:,,,/Images/pacmanbocafechada.png";
            }
        }

        public void AdicionarPontos(int pontos)
        {
            Pontuacao += pontos;
            OnPontuacaoChanged?.Invoke(Pontuacao.ToString());
        }
    }
}
