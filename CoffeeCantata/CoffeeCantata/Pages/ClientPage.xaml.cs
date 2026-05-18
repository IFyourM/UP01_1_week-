using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace CoffeeCantata.Pages
{
    public partial class ClientPage : Page
    {
        Models.УП_01Entities db = new Models.УП_01Entities();
        private Models.Towars selectedProduct;
        private string currentUserFIO = "";  // ДОБАВИТЬ ЭТУ СТРОКУ

        public ClientPage(string fullName)
        {
            InitializeComponent();
            currentUserFIO = fullName;  // СОХРАНЯЕМ ФИО
            FIOBlock.Text = fullName;
            productList.ItemsSource = db.Towars.ToList();
            UpdateOrderButtonVisibility();  // ОБНОВЛЯЕМ ВИДИМОСТЬ КНОПКИ
        }

        // ДОБАВИТЬ ЭТОТ МЕТОД
        public void UpdateOrderButtonVisibility()
        {
            viewOrderButton.Visibility = Helpers.OrderHelper.CurrentOrder.Any() ? Visibility.Visible : Visibility.Collapsed;
        }

        private void AddToOrder_Click(object sender, RoutedEventArgs e)
        {
            if (selectedProduct != null)
            {
                if (selectedProduct.StockQuantity <= 0)
                {
                    MessageBox.Show("Товар отсутствует на складе!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Helpers.OrderHelper.AddToOrder(selectedProduct);
                MessageBox.Show($"Товар \"{selectedProduct.ProductName}\" добавлен к заказу!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                UpdateOrderButtonVisibility();
            }
        }

        private void viewOrderButton_Click(object sender, RoutedEventArgs e)
        {
            Windows.OrderWindow orderWindow = new Windows.OrderWindow(currentUserFIO);
            orderWindow.ShowDialog();
            UpdateOrderButtonVisibility();
        }

        private void goBackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void productList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedProduct = productList.SelectedItem as Models.Towars;
        }
    }
}