using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace UP01_01_Shoes.Pages
{
    /// <summary>
    /// Отображает товары и выполняет поиск, фильтрацию и сортировку.
    /// </summary>
    public partial class ProductsPage : Page
    {
        private List<Product> _products = new List<Product>();

        /// <summary>
        /// Инициализирует страницу товаров.
        /// </summary>
        public ProductsPage()
        {
            InitializeComponent();
            SortComboBox.SelectedIndex = 0;
            List<Supplier> suppliers = new List<Supplier>
            {
                new Supplier { SupplierID = 0, SupplierName = "Все поставщики" }
            };
            suppliers.AddRange(Core.context.Suppliers.OrderBy(s => s.SupplierName).ToList());
            SupplierFilterComboBox.ItemsSource = suppliers;
            SupplierFilterComboBox.SelectedIndex = 0;
            ToolsPanel.Visibility = UserInfo.IsManagerOrAdmin ? Visibility.Visible : Visibility.Collapsed;
            AdminPanel.Visibility = UserInfo.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        /// <summary>
        /// Загружает актуальные данные товаров из базы данных.
        /// </summary>
        private void LoadProducts()
        {
            try
            {
                Core.context.ChangeTracker.Entries().ToList().ForEach(entry => entry.Reload());
                _products = Core.context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Manufacturer)
                    .Include(p => p.Supplier)
                    .Include(p => p.Unit)
                    .ToList();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MBHelper.ShowError("Не удалось загрузить товары.\n" + ex.GetBaseException().Message);
            }
        }

        /// <summary>
        /// Совместно применяет поиск, фильтр поставщика и сортировку.
        /// </summary>
        private void ApplyFilters()
        {
            IEnumerable<Product> result = _products;
            string search = SearchTextBox.Text.Trim();

            if (!string.IsNullOrWhiteSpace(search))
            {
                result = result.Where(p => p.SearchText.IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (SupplierFilterComboBox.SelectedValue is int supplierId && supplierId > 0)
                result = result.Where(p => p.SupplierID == supplierId);

            switch (SortComboBox.SelectedIndex)
            {
                case 1:
                    result = result.OrderBy(p => p.StockQuantity);
                    break;
                case 2:
                    result = result.OrderByDescending(p => p.StockQuantity);
                    break;
            }

            ProductsList.ItemsSource = result.ToList();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsInitialized)
                ApplyFilters();
        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsInitialized)
                ApplyFilters();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (UserInfo.IsAdmin)
                NavigationService?.Navigate(new EditProductPage(null));
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            EditSelectedProduct();
        }

        private void ProductsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            EditSelectedProduct();
        }

        /// <summary>
        /// Открывает выбранный товар в единственной странице редактора.
        /// </summary>
        private void EditSelectedProduct()
        {
            if (!UserInfo.IsAdmin)
                return;

            Product selected = ProductsList.SelectedItem as Product;
            if (selected == null)
            {
                MBHelper.ShowInfo("Выберите товар.");
                return;
            }

            NavigationService?.Navigate(new EditProductPage(selected));
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserInfo.IsAdmin)
                return;

            Product selected = ProductsList.SelectedItem as Product;
            if (selected == null)
            {
                MBHelper.ShowInfo("Выберите товар для удаления.");
                return;
            }

            if (MBHelper.Ask($"Удалить товар «{selected.ProductName}»?") != MessageBoxResult.Yes)
                return;

            try
            {
                if (Core.context.OrderItems.Any(item => item.ProductID == selected.ProductID))
                {
                    MBHelper.ShowWarning("Товар присутствует в заказе и не может быть удалён.");
                    return;
                }

                Core.context.Products.Remove(selected);
                Core.context.SaveChanges();
                MBHelper.ShowInfo("Товар удалён.");
                LoadProducts();
            }
            catch (Exception ex)
            {
                MBHelper.ShowError("Не удалось удалить товар.\n" + ex.GetBaseException().Message);
            }
        }
    }
}
