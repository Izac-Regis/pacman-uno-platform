using System.Windows;
using PacMan.ViewModels;

namespace PacMan.Views
{
    public partial class JanelaPrincipal : Window
    {
        private MenuViewModel _menuViewModel;
        private JogoViewModel _jogoViewModel;

        public JanelaPrincipal()
        {
            InitializeComponent();
            ExibirMenu();
        }

        public void ExibirMenu()
        {
            _menuViewModel = new MenuViewModel();
            _menuViewModel.RequestStartGame += (s, e) => ExibirJogo();
            _menuViewModel.RequestShowScores += (s, e) => ExibirRecordes();
            _menuViewModel.RequestShowMenu += (s, e) => ExibirMenu();
            
            var menuView = new TelaMenu();
            menuView.DataContext = _menuViewModel;
            
            MainContent.Content = menuView;
        }

        public void ExibirJogo()
        {
            _jogoViewModel = new JogoViewModel();
            var gameView = new TelaJogo();
            gameView.DataContext = _jogoViewModel;
            gameView.Focus(); 
            MainContent.Content = gameView;
        }

        public void ExibirRecordes()
        {
             var recordesView = new TelaRecordes();
             recordesView.DataContext = _menuViewModel; 
             MainContent.Content = recordesView;
        }
    }
}
