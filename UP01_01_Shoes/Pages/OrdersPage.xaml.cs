using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace UP01_01_Shoes.Pages
{
    /// <summary>
    /// Отображает заказы и предоставляет администратору действия с ними.
    /// </summary>
    public partial class OrdersPage : Page
    {
        /// <summary>
        /// Инициализирует страницу заказов с учётом роли пользователя.
        /// </summary>
        public OrdersPage()
        {
            InitializeComponent();
            AdminPanel.Visibility = UserInfo.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        /// <summary>
        /// Загружает заказы вместе с составом и связанными данными.
        /// </summary>
        private void LoadOrders()
        {
            try
            {
                Core.context.ChangeTracker.Entries().ToList().ForEach(entry => entry.Reload());
                OrdersList.ItemsSource = Core.context.Orders
                    .Include(o => o.OrderItems.Select(i => i.Product))
                    .Include(o => o.OrderStatus)
                    .Include(o => o.PickupPoint)
                    .Include(o => o.User)
                    .OrderByDescending(o => o.OrderDate)
                    .ThenByDescending(o => o.OrderID)
                    .ToList();
            }
            catch (Exception ex)
            {
                MBHelper.ShowError("Не удалось загрузить заказы.\n" + ex.GetBaseException().Message);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (UserInfo.IsAdmin)
                NavigationService?.Navigate(new EditOrderPage(null));
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            EditSelectedOrder();
        }

        private void OrdersList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            EditSelectedOrder();
        }

        /// <summary>
        /// Открывает выбранный заказ в единой форме редактирования.
        /// </summary>
        private void EditSelectedOrder()
        {
            if (!UserInfo.IsAdmin)
                return;

            Order selected = OrdersList.SelectedItem as Order;
            if (selected == null)
            {
                MBHelper.ShowInfo("Выберите заказ.");
                return;
            }

            NavigationService?.Navigate(new EditOrderPage(selected));
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserInfo.IsAdmin)
                return;

            Order selected = OrdersList.SelectedItem as Order;
            if (selected == null)
            {
                MBHelper.ShowInfo("Выберите заказ для удаления.");
                return;
            }

            if (MBHelper.Ask($"Удалить заказ № {selected.OrderID}?") != MessageBoxResult.Yes)
                return;

            try
            {
                Core.context.Orders.Remove(selected);
                Core.context.SaveChanges();
                MBHelper.ShowInfo("Заказ удалён.");
                LoadOrders();
            }
            catch (Exception ex)
            {
                MBHelper.ShowError("Не удалось удалить заказ.\n" + ex.GetBaseException().Message);
            }
        }
    }
}
