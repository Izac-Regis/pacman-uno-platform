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
        private string _imagemCaminho;
        public int X { get; set; }
        public int Y { get; set; }
        public TipoEntidade Tipo { get; set; }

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

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
