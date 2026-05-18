using System.Windows;

namespace CoffeeCantata
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // При запуске открываем страницу авторизации
            MainFrame.Navigate(new Pages.AuthorizationPage());
        }
    }
}