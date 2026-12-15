using Microsoft.Win32;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace UP02_01_Shoes.Pages
{
    /// <summary>
    /// Добавляет и редактирует товар в одной форме.
    /// </summary>
    public partial class EditProductPage : Page
    {
        private readonly Product _product;
        private readonly string _originalPhotoPath;
        private string _selectedPhotoPath;

        /// <summary>
        /// Инициализирует форму для добавления или изменения товара.
        /// </summary>
        /// <param name="product">Редактируемый товар или null для нового товара.</param>
        public EditProductPage(Product product)
        {
            InitializeComponent();
            _product = product;
            _originalPhotoPath = product?.PhotoPath;
            ProductIdPanel.Visibility = product == null ? Visibility.Collapsed : Visibility.Visible;
            LoadCatalogs();

            if (_product == null)
            {
                Title = "Добавление товара";
                PriceTextBox.Text = "0";
                StockQuantityTextBox.Text = "0";
                DiscountTextBox.Text = "0";
                PhotoImage.Source = LoadImage(Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "images", "picture.png"));
                return;
            }

            Title = "Редактирование товара";
            ProductIdTextBox.Text = _product.ProductID.ToString();
            ArticleTextBox.Text = _product.Article;
            ProductNameTextBox.Text = _product.ProductName;
            DescriptionTextBox.Text = _product.Description;
            CategoryComboBox.SelectedValue = _product.CategoryID;
            ManufacturerComboBox.SelectedValue = _product.ManufacturerID;
            SupplierComboBox.SelectedValue = _product.SupplierID;
            UnitComboBox.SelectedValue = _product.UnitID;
            PriceTextBox.Text = _product.Price.ToString(CultureInfo.CurrentCulture);
            StockQuantityTextBox.Text = _product.StockQuantity.ToString();
            DiscountTextBox.Text = _product.Discount.ToString(CultureInfo.CurrentCulture);
            PhotoImage.Source = LoadImage(_product.PhotoFullPath);
        }

        /// <summary>
        /// Заполняет списки связанных сущностей.
        /// </summary>
        private void LoadCatalogs()
        {
            CategoryComboBox.ItemsSource = Core.context.Categories
                .OrderBy(c => c.CategoryName).ToList();
            ManufacturerComboBox.ItemsSource = Core.context.Manufacturers
                .OrderBy(m => m.ManufacturerName).ToList();
            SupplierComboBox.ItemsSource = Core.context.Suppliers
                .OrderBy(s => s.SupplierName).ToList();
            UnitComboBox.ItemsSource = Core.context.Units
                .OrderBy(u => u.UnitName).ToList();
        }

        private void SelectPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Выбор фотографии товара",
                Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp|Все файлы|*.*"
            };

            if (dialog.ShowDialog() != true)
                return;

            try
            {
                PhotoImage.Source = LoadImage(dialog.FileName);
                _selectedPhotoPath = dialog.FileName;
            }
            catch (Exception ex)
            {
                MBHelper.ShowError("Не удалось открыть изображение.\n" + ex.GetBaseException().Message);
            }
        }

        /// <summary>
        /// Загружает изображение без удержания файла на диске.
        /// </summary>
        /// <param name="path">Путь к файлу изображения.</param>
        /// <returns>Загруженное изображение.</returns>
        private static BitmapImage LoadImage(string path)
        {
            BitmapImage image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.UriSource = new Uri(path, UriKind.Absolute);
            image.EndInit();
            image.Freeze();
            return image;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserInfo.IsAdmin)
                return;

            string article = ArticleTextBox.Text.Trim();
            string productName = ProductNameTextBox.Text.Trim();
            string description = DescriptionTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(article) ||
                string.IsNullOrWhiteSpace(productName) ||
                string.IsNullOrWhiteSpace(description) ||
                CategoryComboBox.SelectedValue == null ||
                ManufacturerComboBox.SelectedValue == null ||
                SupplierComboBox.SelectedValue == null ||
                UnitComboBox.SelectedValue == null)
            {
                MBHelper.ShowWarning("Заполните все обязательные поля и выберите значения во всех списках.");
                return;
            }

            if (!TryParseDecimal(PriceTextBox.Text, out decimal price) || price < 0)
            {
                MBHelper.ShowWarning("Цена должна быть неотрицательным числом.");
                return;
            }

            if (!int.TryParse(StockQuantityTextBox.Text, out int stockQuantity) || stockQuantity < 0)
            {
                MBHelper.ShowWarning("Количество на складе должно быть неотрицательным целым числом.");
                return;
            }

            if (!TryParseDecimal(DiscountTextBox.Text, out decimal discount) || discount < 0 || discount > 100)
            {
                MBHelper.ShowWarning("Скидка должна находиться в диапазоне от 0 до 100 процентов.");
                return;
            }

            int productId = _product?.ProductID ?? 0;
            bool duplicateArticle = Core.context.Products.Any(p =>
                p.ProductID != productId && p.Article == article);
            if (duplicateArticle)
            {
                MBHelper.ShowWarning("Товар с таким артикулом уже существует.");
                return;
            }

            string savedPhotoPath = null;
            Product product = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(_selectedPhotoPath))
                    savedPhotoPath = SaveImportedPhoto(_selectedPhotoPath);

                product = _product ?? new Product();
                product.Article = article;
                product.ProductName = productName;
                product.Description = description;
                product.CategoryID = (int)CategoryComboBox.SelectedValue;
                product.ManufacturerID = (int)ManufacturerComboBox.SelectedValue;
                product.SupplierID = (int)SupplierComboBox.SelectedValue;
                product.UnitID = (int)UnitComboBox.SelectedValue;
                product.Price = price;
                product.StockQuantity = stockQuantity;
                product.Discount = discount;
                product.PhotoPath = savedPhotoPath ?? _originalPhotoPath ?? "images/picture.png";

                if (_product == null)
                    Core.context.Products.Add(product);

                Core.context.SaveChanges();
                DeleteUnusedOldPhoto(_originalPhotoPath, savedPhotoPath);
                MBHelper.ShowInfo("Товар сохранён.");
                NavigateBack();
            }
            catch (Exception ex)
            {
                DeleteImportedFile(savedPhotoPath);
                if (_product != null)
                    _product.PhotoPath = _originalPhotoPath;
                else if (product != null)
                    Core.context.Products.Remove(product);
                MBHelper.ShowError("Не удалось сохранить товар.\n" + ex.GetBaseException().Message);
            }
        }

        /// <summary>
        /// Разбирает дробное число с текущей или инвариантной культурой.
        /// </summary>
        /// <param name="text">Введённое число.</param>
        /// <param name="value">Результат преобразования.</param>
        /// <returns>True, если число распознано.</returns>
        private static bool TryParseDecimal(string text, out decimal value)
        {
            const NumberStyles styles = NumberStyles.AllowLeadingSign |
                                        NumberStyles.AllowDecimalPoint |
                                        NumberStyles.AllowThousands;
            return decimal.TryParse(text, styles, CultureInfo.CurrentCulture, out value) ||
                   decimal.TryParse(text, styles, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>
        /// Уменьшает выбранную фотографию и сохраняет её в каталоге изображений приложения.
        /// </summary>
        /// <param name="sourcePath">Путь к исходной фотографии.</param>
        /// <returns>Относительный путь к сохранённой фотографии.</returns>
        private static string SaveImportedPhoto(string sourcePath)
        {
            BitmapImage source = LoadImage(sourcePath);
            double scale = Math.Min(300.0 / source.PixelWidth, 200.0 / source.PixelHeight);
            scale = Math.Min(scale, 1.0);
            BitmapSource result = scale < 1.0
                ? (BitmapSource)new TransformedBitmap(source, new System.Windows.Media.ScaleTransform(scale, scale))
                : source;

            string imagesDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            Directory.CreateDirectory(imagesDirectory);
            string fileName = Guid.NewGuid().ToString("N") + ".png";
            string fullPath = Path.Combine(imagesDirectory, fileName);
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(result));
            using (FileStream stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
                encoder.Save(stream);

            return "images/" + fileName;
        }

        /// <summary>
        /// Удаляет прежнюю фотографию, если она больше нигде не используется.
        /// </summary>
        /// <param name="oldPhotoPath">Прежний относительный путь.</param>
        /// <param name="newPhotoPath">Новый относительный путь.</param>
        private static void DeleteUnusedOldPhoto(string oldPhotoPath, string newPhotoPath)
        {
            if (string.IsNullOrWhiteSpace(oldPhotoPath) ||
                oldPhotoPath == newPhotoPath ||
                string.Equals(oldPhotoPath, "images/picture.png", StringComparison.OrdinalIgnoreCase) ||
                Core.context.Products.Any(p => p.PhotoPath == oldPhotoPath))
                return;

            DeleteImportedFile(oldPhotoPath);
        }

        /// <summary>
        /// Удаляет файл только из каталога изображений приложения.
        /// </summary>
        /// <param name="relativePath">Относительный путь к файлу.</param>
        private static void DeleteImportedFile(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return;

            string imagesDirectory = Path.GetFullPath(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "images"));
            string fullPath = Path.GetFullPath(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                relativePath.Replace('/', Path.DirectorySeparatorChar)));
            if (fullPath.StartsWith(imagesDirectory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) &&
                File.Exists(fullPath))
                File.Delete(fullPath);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateBack();
        }

        /// <summary>
        /// Возвращает пользователя к списку товаров.
        /// </summary>
        private void NavigateBack()
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
            else
                NavigationService?.Navigate(new ProductsPage());
        }
    }
}
