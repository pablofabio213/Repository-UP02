using ChitaiGorod.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ChitaiGorod
{
    public partial class CatalogWindow : Window
    {
        private string roleName;
        private List<ProductRow> allProducts = new List<ProductRow>();

        public CatalogWindow(string role, string userName)
        {
            InitializeComponent();
            roleName = role;
            UserTextBlock.Text = userName + " (" + roleName + ")";
            if (roleName == "Менеджер" || roleName == "Администратор")
            {
                ToolsPanel.Visibility = Visibility.Visible;
            }
            if (roleName == "Менеджер" || roleName == "Администратор")
            {
                OrdersButton.Visibility = Visibility.Visible;
            }
            if (roleName == "Администратор")
            {
                AdminPanel.Visibility = Visibility.Visible;
            }
            LoadProducts();
        }

        private void LoadProducts()
        {
            // Загружаем товары и связанные с ними данные из базы.
            try
            {
                using (ChitaiGorodContext db = new ChitaiGorodContext())
                {
                    var products = db.Products.Include(p => p.IdCategoryNavigation).Include(p => p.IdManufacturerNavigation).Include(p => p.IdUnitNavigation).Include(p => p.ProductSuppliers).ThenInclude(ps => ps.IdSupplierNavigation).ToList();
                    allProducts.Clear();
                    foreach (Product product in products)
                    {
                        ProductRow row = new ProductRow();
                        row.Id = product.Id;
                        row.Article = product.Article;
                        row.Name = product.Name;
                        row.Category = product.IdCategoryNavigation.Name;
                        row.Description = "";
                        if (product.Description != null)
                        {
                            row.Description = product.Description;
                        }
                        row.Manufacturer = product.IdManufacturerNavigation.Name;
                        row.Supplier = "";
                        foreach (ProductSupplier productSupplier in product.ProductSuppliers)
                        {
                            if (row.Supplier != "")
                            {
                                row.Supplier += ", ";
                            }
                            row.Supplier += productSupplier.IdSupplierNavigation.Name;
                        }
                        row.Price = product.Price;
                        row.FinalPrice = Math.Round(product.Price * (100 - product.Discount) / 100m, 2);
                        row.Discount = product.Discount;
                        row.Unit = product.IdUnitNavigation.Name;
                        row.CountInStock = product.CountInStock;
                        row.HasDiscount = product.Discount > 0;
                        row.HasHighDiscount = product.Discount > 25;
                        row.IsOutOfStock = product.CountInStock == 0;
                        string imagePath = "";
                        if (product.Image != null)
                        {
                            imagePath = product.Image;
                        }
                        row.ImageSource = GetProductImage(imagePath);
                        row.ManufacturerLine = "Производитель: " + row.Manufacturer;
                        row.SupplierLine = "Поставщик: " + row.Supplier;
                        row.UnitLine = "Единица: " + row.Unit;
                        row.StockLine = "На складе: " + row.CountInStock + "; ";
                        row.ArticleLine = "Артикул: " + row.Article;
                        allProducts.Add(row);
                    }
                }

                CategoryComboBox.Items.Clear();
                CategoryComboBox.Items.Add("Все категории");
                foreach (ProductRow product in allProducts)
                {
                    bool categoryAlreadyAdded = false;
                    foreach (object item in CategoryComboBox.Items)
                    {
                        if (item.ToString() == product.Category)
                        {
                            categoryAlreadyAdded = true;
                        }
                    }
                    if (!categoryAlreadyAdded)
                    {
                        CategoryComboBox.Items.Add(product.Category);
                    }
                }
                CategoryComboBox.SelectedIndex = 0;
                DiscountComboBox.SelectedIndex = 0;
                SortComboBox.SelectedIndex = 0;
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить товары. Проверьте подключение к базе данных.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private ImageSource GetProductImage(string imagePath)
        {
            string path = "";
            if (imagePath != "")
            {
                if (File.Exists(imagePath))
                {
                    path = imagePath;
                }
                else
                {
                    string relativePath = imagePath.Replace('/', '\\').TrimStart('\\');
                    path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
                    if (!File.Exists(path))
                    {
                        path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "img", Path.GetFileName(relativePath));
                    }
                }
            }
            try
            {
                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                if (File.Exists(path))
                {
                    image.UriSource = new Uri(Path.GetFullPath(path), UriKind.Absolute);
                }
                else
                {
                    image.UriSource = new Uri("pack://application:,,,/picture.png", UriKind.Absolute);
                }
                image.EndInit();
                return image;
            }
            catch
            {
                BitmapImage placeholder = new BitmapImage();
                placeholder.BeginInit();
                placeholder.UriSource = new Uri("pack://application:,,,/picture.png", UriKind.Absolute);
                placeholder.EndInit();
                return placeholder;
            }
        }

        private bool SearchTextFound(string searchText, string productText)
        {
            if (productText.ToLower().Contains(searchText))
            {
                return true;
            }
            return false;
        }

        private void ApplyFilters()
        {
            // Собираем список по поиску и выбранным фильтрам.
            List<ProductRow> visibleProducts = new List<ProductRow>();
            string searchText = SearchTextBox.Text.ToLower();
            string category = "Все категории";
            if (CategoryComboBox.SelectedItem != null)
            {
                category = (string)CategoryComboBox.SelectedItem;
            }
            int discountRange = DiscountComboBox.SelectedIndex;

            foreach (ProductRow product in allProducts)
            {
                bool searchMatches = false;
                if (searchText == "" || SearchTextFound(searchText, product.Article) || SearchTextFound(searchText, product.Name) || SearchTextFound(searchText, product.Category) || SearchTextFound(searchText, product.Description) || SearchTextFound(searchText, product.Manufacturer) || SearchTextFound(searchText, product.Supplier) || SearchTextFound(searchText, product.Unit))
                {
                    searchMatches = true;
                }
                bool categoryMatches = category == "Все категории" || product.Category == category;
                bool discountMatches = true;
                if (discountRange == 1 && product.Discount > 12)
                {
                    discountMatches = false;
                }
                if (discountRange == 2 && (product.Discount < 13 || product.Discount > 16))
                {
                    discountMatches = false;
                }
                if (discountRange == 3 && product.Discount < 17)
                {
                    discountMatches = false;
                }
                if (searchMatches && categoryMatches && discountMatches)
                {
                    visibleProducts.Add(product);
                }
            }

            // Сортируем подходящие товары циклами.
            int sortNumber = SortComboBox.SelectedIndex;
            for (int i = 0; i < visibleProducts.Count; i++)
            {
                for (int j = i + 1; j < visibleProducts.Count; j++)
                {
                    bool needSwap = false;
                    if (sortNumber == 1 && string.Compare(visibleProducts[i].Name, visibleProducts[j].Name) > 0)
                    {
                        needSwap = true;
                    }
                    if (sortNumber == 2 && visibleProducts[i].FinalPrice > visibleProducts[j].FinalPrice)
                    {
                        needSwap = true;
                    }
                    if (sortNumber == 3 && visibleProducts[i].FinalPrice < visibleProducts[j].FinalPrice)
                    {
                        needSwap = true;
                    }
                    if (sortNumber == 4 && visibleProducts[i].CountInStock > visibleProducts[j].CountInStock)
                    {
                        needSwap = true;
                    }
                    if (sortNumber == 5 && visibleProducts[i].CountInStock < visibleProducts[j].CountInStock)
                    {
                        needSwap = true;
                    }
                    if (needSwap)
                    {
                        ProductRow temp = visibleProducts[i];
                        visibleProducts[i] = visibleProducts[j];
                        visibleProducts[j] = temp;
                    }
                }
            }
            ProductsList.ItemsSource = visibleProducts;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void DiscountComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void OpenProductEditWindow(int productId)
        {
            ProductEditWindow window = new ProductEditWindow(productId);
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void ProductsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (roleName == "Администратор" && ProductsList.SelectedItem != null)
            {
                ProductRow product = (ProductRow)ProductsList.SelectedItem;
                OpenProductEditWindow(product.Id);
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();
            Close();
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow window = new OrdersWindow(roleName == "Администратор");
            window.Owner = this;
            window.ShowDialog();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            OpenProductEditWindow(0);
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsList.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите товар.", "Изменение товара", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            ProductRow product = (ProductRow)ProductsList.SelectedItem;
            OpenProductEditWindow(product.Id);
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsList.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите товар.", "Удаление товара", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            ProductRow selectedProduct = (ProductRow)ProductsList.SelectedItem;
            MessageBoxResult answer = MessageBox.Show("Удалить товар " + selectedProduct.Name + "?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }
            try
            {
                using (ChitaiGorodContext db = new ChitaiGorodContext())
                {
                    List<OrderItem> orderItems = db.OrderItems.Where(item => item.ProductId == selectedProduct.Id).ToList();
                    if (orderItems.Count > 0)
                    {
                        MessageBox.Show("Нельзя удалить товар, который уже есть в заказе.", "Удаление товара", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    var product = db.Products.FirstOrDefault(item => item.Id == selectedProduct.Id);
                    if (product == null)
                    {
                        MessageBox.Show("Товар уже удален. Обновите список.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        LoadProducts();
                        return;
                    }
                    List<ProductSupplier> links = db.ProductSuppliers.Where(item => item.ProductId == product.Id).ToList();
                    foreach (ProductSupplier link in links)
                    {
                        db.ProductSuppliers.Remove(link);
                    }
                    db.Products.Remove(product);
                    db.SaveChanges();
                }
                MessageBox.Show("Товар удален.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить товар. Проверьте данные и повторите действие.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class ProductRow
    {
        public int Id { get; set; }
        public string Article { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string Manufacturer { get; set; }
        public string Supplier { get; set; }
        public decimal Price { get; set; }
        public decimal FinalPrice { get; set; }
        public short Discount { get; set; }
        public string Unit { get; set; }
        public int CountInStock { get; set; }
        public ImageSource ImageSource { get; set; }
        public string ManufacturerLine { get; set; }
        public string SupplierLine { get; set; }
        public string UnitLine { get; set; }
        public string StockLine { get; set; }
        public string ArticleLine { get; set; }
        public bool HasDiscount { get; set; }
        public bool HasHighDiscount { get; set; }
        public bool IsOutOfStock { get; set; }

        public ProductRow()
        {
            Article = "";
            Name = "";
            Category = "";
            Description = "";
            Manufacturer = "";
            Supplier = "";
            Unit = "";
            ImageSource = new BitmapImage();
            ManufacturerLine = "";
            SupplierLine = "";
            UnitLine = "";
            StockLine = "";
            ArticleLine = "";
        }
    }
}



