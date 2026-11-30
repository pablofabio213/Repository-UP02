using ChitaiGorod.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ChitaiGorod
{
    public partial class ProductEditWindow : Window
    {
        private int productId;
        private string selectedPhoto = "";
        private string oldPhoto = "";

        public ProductEditWindow(int id)
        {
            InitializeComponent();
            productId = id;
            if (productId == 0)
            {
                Title = "Добавление товара";
                IdLabel.Visibility = Visibility.Collapsed;
                IdTextBox.Visibility = Visibility.Collapsed;
            }
            else
            {
                Title = "Изменение товара";
            }
            try
            {
                LoadLists();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить списки для товара. Проверьте подключение к базе данных.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }
            if (productId != 0)
            {
                LoadProduct();
            }
            else
            {
                LoadPhoto("picture.png");
            }
        }

        private void LoadLists()
        {
            // Загружаем варианты из базы в списки.
            using (ChitaiGorodContext db = new ChitaiGorodContext())
            {
                CategoryComboBox.ItemsSource = db.Categories.ToList();
                ManufacturerComboBox.ItemsSource = db.Manufacturers.ToList();
                SupplierComboBox.ItemsSource = db.Suppliers.ToList();
                UnitComboBox.ItemsSource = db.Units.ToList();
            }
            if (CategoryComboBox.Items.Count > 0)
            {
                CategoryComboBox.SelectedIndex = 0;
                ManufacturerComboBox.SelectedIndex = 0;
                SupplierComboBox.SelectedIndex = 0;
                UnitComboBox.SelectedIndex = 0;
            }
        }

        private void LoadProduct()
        {
            try
            {
                using (ChitaiGorodContext db = new ChitaiGorodContext())
                {
                    var product = db.Products.Include(p => p.ProductSuppliers).FirstOrDefault(p => p.Id == productId);
                    if (product == null)
                    {
                        MessageBox.Show("Товар не найден в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        Close();
                        return;
                    }
                    IdTextBox.Text = product.Id.ToString();
                    ArticleTextBox.Text = product.Article;
                    NameTextBox.Text = product.Name;
                    CategoryComboBox.SelectedValue = product.IdCategory;
                    DescriptionTextBox.Text = product.Description;
                    ManufacturerComboBox.SelectedValue = product.IdManufacturer;
                    UnitComboBox.SelectedValue = product.IdUnit;
                    PriceTextBox.Text = product.Price.ToString();
                    CountTextBox.Text = product.CountInStock.ToString();
                    DiscountTextBox.Text = product.Discount.ToString();
                    if (product.ProductSuppliers.Count > 0)
                    {
                        foreach (ProductSupplier productSupplier in product.ProductSuppliers)
                        {
                            SupplierComboBox.SelectedValue = productSupplier.IdSupplier;
                            break;
                        }
                    }
                    if (product.Image != null)
                    {
                        oldPhoto = product.Image;
                    }
                    LoadPhoto(oldPhoto);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить товар. Проверьте подключение к базе данных.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadPhoto(string photoPath)
        {
            string fullPath = photoPath;
            if (!File.Exists(fullPath))
            {
                string relativePath = photoPath.Replace('/', '\\').TrimStart('\\');
                fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
            }
            if (!File.Exists(fullPath))
            {
                fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "img", System.IO.Path.GetFileName(photoPath));
            }
            try
            {
                BitmapImage image = new BitmapImage();
                image.BeginInit();
                if (File.Exists(fullPath))
                {
                    image.UriSource = new Uri(System.IO.Path.GetFullPath(fullPath), UriKind.Absolute);
                }
                else
                {
                    image.UriSource = new Uri("pack://application:,,,/picture.png", UriKind.Absolute);
                }
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.EndInit();
                PhotoImage.Source = image;
            }
            catch
            {
                PhotoImage.Source = null;
            }
        }

        private void ChoosePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp";
            if (dialog.ShowDialog() == true)
            {
                selectedPhoto = dialog.FileName;
                LoadPhoto(selectedPhoto);
            }
        }

        private string SavePhoto()
        {
            if (selectedPhoto == "")
            {
                return oldPhoto;
            }
            BitmapImage source = new BitmapImage();
            source.BeginInit();
            source.UriSource = new Uri(selectedPhoto, UriKind.Absolute);
            source.CacheOption = BitmapCacheOption.OnLoad;
            source.EndInit();
            double widthScale = 300.0 / source.PixelWidth;
            double heightScale = 200.0 / source.PixelHeight;
            double scale = widthScale;
            if (heightScale < scale)
            {
                scale = heightScale;
            }
            if (scale > 1)
            {
                scale = 1;
            }
            TransformedBitmap resizedPhoto = new TransformedBitmap(source, new ScaleTransform(scale, scale));
            string imageFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "img");
            Directory.CreateDirectory(imageFolder);
            string fileName = "product_" + DateTime.Now.Ticks.ToString() + ".png";
            string fullPath = System.IO.Path.Combine(imageFolder, fileName);
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(resizedPhoto));
            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            {
                encoder.Save(stream);
            }
            return "img\\" + fileName;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем поля перед сохранением.
            decimal price;
            int count;
            int discount;
            if (ArticleTextBox.Text == "" || NameTextBox.Text == "")
            {
                MessageBox.Show("Заполните артикул и название товара.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(PriceTextBox.Text, out price) || price < 0)
            {
                MessageBox.Show("Введите цену не меньше нуля.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(CountTextBox.Text, out count) || count < 0)
            {
                MessageBox.Show("Введите количество на складе не меньше нуля.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(DiscountTextBox.Text, out discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть от 0 до 100 процентов.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (CategoryComboBox.SelectedValue == null || ManufacturerComboBox.SelectedValue == null || SupplierComboBox.SelectedValue == null || UnitComboBox.SelectedValue == null)
            {
                MessageBox.Show("Заполните списки категории, производителя, поставщика и единицы измерения.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (ChitaiGorodContext db = new ChitaiGorodContext())
                {
                    Product product;
                    if (productId == 0)
                    {
                        product = new Product();
                        product.Article = ArticleTextBox.Text.Trim();
                        db.Products.Add(product);
                    }
                    else
                    {
                        var foundProduct = db.Products.FirstOrDefault(p => p.Id == productId);
                        if (foundProduct == null)
                        {
                            MessageBox.Show("Товар не найден. Закройте окно и обновите список.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        product = foundProduct;
                        product.Article = ArticleTextBox.Text.Trim();
                    }
                    product.Name = NameTextBox.Text.Trim();
                    product.IdCategory = (int)CategoryComboBox.SelectedValue;
                    product.Description = DescriptionTextBox.Text.Trim();
                    product.IdManufacturer = (int)ManufacturerComboBox.SelectedValue;
                    product.IdUnit = (int)UnitComboBox.SelectedValue;
                    product.Price = price;
                    product.CountInStock = count;
                    product.Discount = (short)discount;
                    product.Image = SavePhoto();
                    // Сохраняем товар, чтобы база присвоила ему ID.
                    db.SaveChanges();
                    if (selectedPhoto != "" && oldPhoto != "")
                    {
                        var samePhotoProducts = db.Products.Where(p => p.Id != product.Id && p.Image == oldPhoto).ToList();
                        if (samePhotoProducts.Count == 0)
                        {
                            string oldFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "img", System.IO.Path.GetFileName(oldPhoto));
                            if (File.Exists(oldFilePath))
                            {
                                File.Delete(oldFilePath);
                            }
                        }
                    }

                    var oldSuppliers = db.ProductSuppliers.Where(ps => ps.ProductId == product.Id).ToList();
                    foreach (ProductSupplier oldSupplier in oldSuppliers)
                    {
                        db.ProductSuppliers.Remove(oldSupplier);
                    }
                    ProductSupplier productSupplier = new ProductSupplier();
                    productSupplier.ProductId = product.Id;
                    productSupplier.IdSupplier = (int)SupplierComboBox.SelectedValue;
                    db.ProductSuppliers.Add(productSupplier);
                    // Сохраняем связь товара с поставщиком.
                    db.SaveChanges();
                }
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить товар. Проверьте поля и подключение к базе данных.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}













