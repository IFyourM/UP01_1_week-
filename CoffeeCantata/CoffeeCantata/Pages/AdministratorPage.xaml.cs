using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace CoffeeCantata.Pages
{
    public partial class AdministratorPage : Page
    {
        Models.УП_01Entities db = new Models.УП_01Entities();
        List<Models.Towars> products = new List<Models.Towars>();
        private Models.Towars selectedProduct;

        public AdministratorPage(string fullName)
        {
            InitializeComponent();
            FIOBlock.Text = fullName;

            LoadData();
        }

        private void LoadData()
        {
            products = db.Towars.ToList();
            productList.ItemsSource = products;

            
            var suppliers = db.Supliers.ToList();
            suppliers.Insert(0, new Models.Supliers { IDSupliers = 0, Suplier = "Все поставщики" });
            filterBox.ItemsSource = suppliers;
            filterBox.SelectedIndex = 0;
            filterBox.DisplayMemberPath = "Suplier";  
            filterBox.SelectedValuePath = "IDSupliers";
        }

        private void goBackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void searchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = searchBox.Text.ToLower();

            products = db.Towars.Where(x =>
                x.ProductName.ToLower().Contains(searchText) ||
                (x.ProductDescription != null && x.ProductDescription.ToLower().Contains(searchText))
            ).ToList();

            ApplyFilter();
        }

        private void filterBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var filtered = products.AsEnumerable();

            if (filterBox.SelectedIndex > 0 && filterBox.SelectedItem != null)
            {
                var selectedSupplier = filterBox.SelectedItem as Models.Supliers;
                if (selectedSupplier != null)
                {
                    filtered = filtered.Where(x => x.IDSupplier == selectedSupplier.IDSupliers);
                }
            }

            productList.ItemsSource = filtered.ToList();
        }

        private void sortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sortBox.SelectedIndex == 0)
            {
                productList.Items.SortDescriptions.Clear();
                productList.Items.SortDescriptions.Add(new SortDescription("StockQuantity", ListSortDirection.Ascending));
                productList.Items.Refresh();
            }
            else if (sortBox.SelectedIndex == 1)
            {
                productList.Items.SortDescriptions.Clear();
                productList.Items.SortDescriptions.Add(new SortDescription("StockQuantity", ListSortDirection.Descending));
                productList.Items.Refresh();
            }
        }

        private void productList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedProduct = productList.SelectedItem as Models.Towars;
        }

        private void addButton_Click(object sender, RoutedEventArgs e)
        {
            Windows.AddEditWindow addWindow = new Windows.AddEditWindow();
            if (addWindow.ShowDialog() == false)
            {
                LoadData();
            }
        }

        private void editButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для редактирования.", "Уведомление",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Windows.AddEditWindow editWindow = new Windows.AddEditWindow(selectedProduct);
            if (editWindow.ShowDialog() == false)
            {
                LoadData();
            }
        }

        private void deleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для удаления.", "Уведомление",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите удалить товар?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    db.Towars.Remove(selectedProduct);
                    db.SaveChanges();
                    LoadData();
                    MessageBox.Show("Товар успешно удален.", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch
                {
                    MessageBox.Show("Нельзя удалить товар, так как он участвует в заказах.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
    }
}