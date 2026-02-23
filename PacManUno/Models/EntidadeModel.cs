using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PacManUno.Models
{
    public enum TipoEntidade
    {
        Vazio,
        Parede,
        Pacman,
        Ponto,
        SuperPonto,
        Fantasma
    }

    public class EntidadeModel : INotifyPropertyChanged
    {
        private string _imagemCaminho = string.Empty;
        public int X { get; set; }
        public int Y { get; set; }
        public TipoEntidade Tipo { get; set; }
        public bool IsScared { get; set; }
        public bool IsDead { get; set; }
        public DateTime? ScaredUntil { get; set; }
        public DateTime? DeadUntil { get; set; }
        public string? CorOriginal { get; set; }
        public string DirecaoAtual { get; set; } = string.Empty;

        public string ImagemCaminho
        {
            get => _imagemCaminho;
            set
            {
                if (_imagemCaminho != value)
                {
                    _imagemCaminho = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public override bool Equals(object? obj)
        {
            if (obj is EntidadeModel other)
            {
                return X == other.X && Y == other.Y && Tipo == other.Tipo;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Tipo);
        }
    }
}

