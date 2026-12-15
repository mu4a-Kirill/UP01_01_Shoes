using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP01_01_Shoes.Pages
{
    /// <summary>
    /// Добавляет заказ и изменяет его данные и состав.
    /// </summary>
    public partial class EditOrderPage : Page
    {
        private readonly Order _order;

        /// <summary>
        /// Инициализирует форму для добавления или изменения заказа.
        /// </summary>  
        public EditOrderPage(Order order)
        {
            InitializeComponent();
            _order = order;
            LoadCatalogs();

            if (_order == null)
            {
                Title = "Добавление заказа";
                OrderIdTextBox.Text = "Назначается автоматически";
                OrderDatePicker.SelectedDate = DateTime.Today;
                DeliveryDatePicker.SelectedDate = DateTime.Today.AddDays(3);
                return;
            }

            Title = "Редактирование заказа";
            OrderIdTextBox.Text = _order.OrderID.ToString();
            UserComboBox.SelectedValue = _order.UserID;
            StatusComboBox.SelectedValue = _order.OrderStatusID;
            PickupPointComboBox.SelectedValue = _order.PickupPointID;
            ReceiptCodeTextBox.Text = _order.ReceiptCode;
            OrderDatePicker.SelectedDate = _order.OrderDate;
            DeliveryDatePicker.SelectedDate = _order.DeliveryDate;
            OrderItemsTextBox.Text = string.Join(", ", _order.OrderItems
                .SelectMany(i => new[] { i.Product.Article, i.Quantity.ToString() }));
        }

        /// <summary>
        /// Заполняет списки клиентов, статусов и пунктов выдачи.
        /// </summary>
        private void LoadCatalogs()
        {
            UserComboBox.ItemsSource = Core.context.Users
                .Where(u => u.RoleID == 3)
                .OrderBy(u => u.FullName)
                .ToList();
            StatusComboBox.ItemsSource = Core.context.OrderStatuses
                .OrderBy(s => s.StatusName)
                .ToList();
            PickupPointComboBox.ItemsSource = Core.context.PickupPoints
                .OrderBy(p => p.Address)
                .ToList();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserInfo.IsAdmin)
                return;

            if (UserComboBox.SelectedValue == null ||
                StatusComboBox.SelectedValue == null ||
                PickupPointComboBox.SelectedValue == null ||
                string.IsNullOrWhiteSpace(ReceiptCodeTextBox.Text) ||
                OrderDatePicker.SelectedDate == null ||
                DeliveryDatePicker.SelectedDate == null)
            {
                MBHelper.ShowWarning("Заполните все поля заказа.");
                return;
            }

            if (DeliveryDatePicker.SelectedDate.Value.Date < OrderDatePicker.SelectedDate.Value.Date)
            {
                MBHelper.ShowWarning("Дата доставки не может быть раньше даты заказа.");
                return;
            }

            if (!TryParseItems(out List<OrderItem> items, out string error))
            {
                MBHelper.ShowWarning(error);
                return;
            }

            try
            {
                using (DbContextTransaction transaction = Core.context.Database.BeginTransaction())
                {
                    try
                    {
                        Order order = _order ?? new Order();
                        order.UserID = (int)UserComboBox.SelectedValue;
                        order.OrderStatusID = (int)StatusComboBox.SelectedValue;
                        order.PickupPointID = (int)PickupPointComboBox.SelectedValue;
                        order.ReceiptCode = ReceiptCodeTextBox.Text.Trim();
                        order.OrderDate = OrderDatePicker.SelectedDate.Value.Date;
                        order.DeliveryDate = DeliveryDatePicker.SelectedDate.Value.Date;

                        if (_order == null)
                        {
                            Core.context.Orders.Add(order);
                        }
                        else
                        {
                            List<OrderItem> oldItems = Core.context.OrderItems
                                .Where(i => i.OrderID == order.OrderID)
                                .ToList();
                            Core.context.OrderItems.RemoveRange(oldItems);
                            Core.context.SaveChanges();
                        }

                        foreach (OrderItem item in items)
                        {
                            Core.context.OrderItems.Add(new OrderItem
                            {
                                Order = order,
                                ProductID = item.ProductID,
                                Quantity = item.Quantity
                            });
                        }

                        Core.context.SaveChanges();
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }

                MBHelper.ShowInfo("Заказ сохранён.");
                NavigateBack();
            }
            catch (Exception ex)
            {
                MBHelper.ShowError("Не удалось сохранить заказ.\n" + ex.GetBaseException().Message);
            }
        }

        /// <summary>
        /// Проверяет текстовый состав заказа и существование артикулов.
        /// </summary>
        private bool TryParseItems(out List<OrderItem> items, out string error)
        {
            items = new List<OrderItem>();
            error = null;
            string[] parts = OrderItemsTextBox.Text
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => p.Length > 0)
                .ToArray();

            if (parts.Length == 0 || parts.Length % 2 != 0)
            {
                error = "Укажите состав в формате: А112Т4, 2, F635R4, 2.";
                return false;
            }

            Dictionary<string, Product> products = Core.context.Products
                .ToList()
                .ToDictionary(p => p.Article, StringComparer.OrdinalIgnoreCase);
            HashSet<string> usedArticles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int index = 0; index < parts.Length; index += 2)
            {
                string article = parts[index];
                if (!products.TryGetValue(article, out Product product))
                {
                    error = $"Товар с артикулом «{article}» не найден.";
                    return false;
                }

                if (!usedArticles.Add(article))
                {
                    error = $"Товар «{article}» указан в заказе более одного раза.";
                    return false;
                }

                if (!int.TryParse(parts[index + 1], out int quantity) || quantity <= 0)
                {
                    error = $"Количество товара «{article}» должно быть положительным целым числом.";
                    return false;
                }

                items.Add(new OrderItem
                {
                    ProductID = product.ProductID,
                    Quantity = quantity
                });
            }

            return true;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateBack();
        }

        /// <summary>
        /// Возвращает пользователя к списку заказов.
        /// </summary>
        private void NavigateBack()
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
            else
                NavigationService?.Navigate(new OrdersPage());
        }
    }
}
