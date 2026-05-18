using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace CoffeeCantata.Pages
{
    public partial class ManagerPage : Page
    {
        Models.УП_01Entities db = new Models.УП_01Entities();
        List<Models.Towars> products = new List<Models.Towars>();

        public ManagerPage(string fullName)
        {
            InitializeComponent();
            FIOBlock.Text = fullName;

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
    }
}