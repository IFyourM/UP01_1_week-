using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace CoffeeCantata.Windows
{
    public partial class AddEditWindow : Window
    {
        Models.УП_01Entities db = new Models.УП_01Entities();
        Models.Towars product = new Models.Towars();
        bool isEdit = false;
        byte[] selectedImageBytes = null;

        public AddEditWindow()
        {
            InitializeComponent();
            LoadComboBoxes();
        }

        public AddEditWindow(Models.Towars existingProduct)
        {
            InitializeComponent();
            isEdit = true;
            product = existingProduct;
            LoadComboBoxes();
            LoadProductData();
        }

        private void LoadComboBoxes()
        {
            categoryBox.ItemsSource = db.ProductCategories.ToList();
            manufacturerBox.ItemsSource = db.Manufactures.ToList();
            supplierBox.ItemsSource = db.Supliers.ToList();
            unitBox.ItemsSource = db.UnitsOfMeasure.ToList();
        }

        private void LoadProductData()
        {
            nameBox.Text = product.ProductName;
            categoryBox.SelectedItem = db.ProductCategories.FirstOrDefault(x => x.IDProductcategorie == product.IDProductCategory);
            descriptionBox.Text = product.ProductDescription;
            manufacturerBox.SelectedItem = db.Manufactures.FirstOrDefault(x => x.IDManufactures == product.IDManufacturer);
            supplierBox.SelectedItem = db.Supliers.FirstOrDefault(x => x.IDSupliers == product.IDSupplier);
            priceBox.Text = product.Price.ToString();
            unitBox.SelectedItem = db.UnitsOfMeasure.FirstOrDefault(x => x.IDUnitsOfMeasure == product.IDUnitOfMeasure);
            stockBox.Text = product.StockQuantity.ToString();
            discountBox.Text = product.ActiveDiscount.ToString();

            if (product.Photo != null && product.Photo.Length > 0)
            {
                BitmapImage image = new BitmapImage();
                using (MemoryStream stream = new MemoryStream(product.Photo))
                {
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.StreamSource = stream;
                    image.EndInit();
                }
                imageBox.Source = image;
            }
        }

        private void imageButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.jpg, *.png, *.jpeg) | *.jpg; *.png; *.jpeg";

            if (openFileDialog.ShowDialog() == true)
            {
                selectedImageBytes = File.ReadAllBytes(openFileDialog.FileName);

                BitmapImage image = new BitmapImage();
                using (MemoryStream stream = new MemoryStream(selectedImageBytes))
                {
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.StreamSource = stream;
                    image.EndInit();
                }
                imageBox.Source = image;
            }
        }

        private void saveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(nameBox.Text))
                {
                    MessageBox.Show("Введите наименование товара!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(priceBox.Text) || !double.TryParse(priceBox.Text, out double price))
                {
                    MessageBox.Show("Введите корректную цену!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(stockBox.Text, out int stock))
                {
                    MessageBox.Show("Введите корректное количество!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int discount = 0;
                if (!string.IsNullOrEmpty(discountBox.Text))
                {
                    int.TryParse(discountBox.Text, out discount);
                }

                if (isEdit)
                {
                    // Редактирование
                    product.ProductName = nameBox.Text;
                    product.IDProductCategory = (categoryBox.SelectedItem as Models.ProductCategories)?.IDProductcategorie ?? 0;
                    product.ProductDescription = descriptionBox.Text;
                    product.IDManufacturer = (manufacturerBox.SelectedItem as Models.Manufactures)?.IDManufactures ?? 0;
                    product.IDSupplier = (supplierBox.SelectedItem as Models.Supliers)?.IDSupliers ?? 0;
                    product.Price = price;
                    product.IDUnitOfMeasure = (unitBox.SelectedItem as Models.UnitsOfMeasure)?.IDUnitsOfMeasure ?? 0;
                    product.StockQuantity = stock;
                    product.ActiveDiscount = discount;

                    if (selectedImageBytes != null)
                    {
                        product.Photo = selectedImageBytes;
                    }

                    db.SaveChanges();
                    MessageBox.Show("Товар успешно обновлен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Добавление
                    Models.Towars newProduct = new Models.Towars()
                    {
                        ProductName = nameBox.Text,
                        IDProductCategory = (categoryBox.SelectedItem as Models.ProductCategories)?.IDProductcategorie ?? 0,
                        ProductDescription = descriptionBox.Text,
                        IDManufacturer = (manufacturerBox.SelectedItem as Models.Manufactures)?.IDManufactures ?? 0,
                        IDSupplier = (supplierBox.SelectedItem as Models.Supliers)?.IDSupliers ?? 0,
                        Price = price,
                        IDUnitOfMeasure = (unitBox.SelectedItem as Models.UnitsOfMeasure)?.IDUnitsOfMeasure ?? 0,
                        StockQuantity = stock,
                        ActiveDiscount = discount,
                        Photo = selectedImageBytes
                    };

                    db.Towars.Add(newProduct);
                    db.SaveChanges();
                    MessageBox.Show("Товар успешно добавлен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DialogResult = false;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}