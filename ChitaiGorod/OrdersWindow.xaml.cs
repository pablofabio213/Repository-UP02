using ChitaiGorod.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace ChitaiGorod
{
    public partial class OrdersWindow : Window
    {
        private bool administrator;

        public OrdersWindow(bool isAdministrator)
        {
            InitializeComponent();
            administrator = isAdministrator;
            if (administrator)
            {
                AdminPanel.Visibility = Visibility.Visible;
            }
            LoadOrders();
        }

        private void LoadOrders()
        {
            // Загружаем заказы вместе с их статусами и адресами.
            try
            {
                using (ChitaiGorodContext db = new ChitaiGorodContext())
                {
                    var orders = db.Orders.Include(o => o.Status).Include(o => o.Address).ThenInclude(a => a.Street).ThenInclude(s => s.City).ToList();
                    List<OrderRow> orderRows = new List<OrderRow>();
                    foreach (Order order in orders)
                    {
                        OrderRow row = new OrderRow();
                        row.Id = order.Id;
                        row.CodeLine = "Артикул заказа: " + order.CodeTovar;
                        row.StatusLine = "Статус заказа: " + order.Status.Name;
                        row.AddressLine = "Адрес пункта выдачи: " + MakeAddress(order.Address);
                        if (order.DataOrder != null)
                        {
                            row.OrderDateLine = "Дата заказа: " + order.DataOrder.Value.ToString("dd.MM.yyyy");
                        }
                        else
                        {
                            row.OrderDateLine = "Дата заказа не указана";
                        }
                        if (order.DataDelivery != null)
                        {
                            row.DeliveryDateLine = "Дата доставки: " + order.DataDelivery.Value.ToString("dd.MM.yyyy");
                        }
                        else
                        {
                            row.DeliveryDateLine = "Дата доставки не указана";
                        }
                        orderRows.Add(row);
                    }
                    OrdersList.ItemsSource = orderRows;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить заказы. Проверьте подключение к базе данных.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string MakeAddress(Address address)
        {
            string text = address.Street.City.Name + ", " + address.Street.Name;
            if (address.NumberHouse != null)
            {
                text += ", д. " + address.NumberHouse;
            }
            if (address.MailHouse != null)
            {
                text += ", " + address.MailHouse;
            }
            return text;
        }

        private void OrdersList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (administrator && OrdersList.SelectedItem != null)
            {
                OrderRow order = (OrderRow)OrdersList.SelectedItem;
                OpenOrderWindow(order.Id);
            }
        }

        private void OpenOrderWindow(int orderId)
        {
            OrderEditWindow window = new OrderEditWindow(orderId);
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            OpenOrderWindow(0);
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersList.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите заказ.", "Изменение заказа", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            OrderRow selectedOrder = (OrderRow)OrdersList.SelectedItem;
            OpenOrderWindow(selectedOrder.Id);
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersList.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите заказ.", "Удаление заказа", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            OrderRow selectedOrder = (OrderRow)OrdersList.SelectedItem;
            MessageBoxResult answer = MessageBox.Show("Удалить заказ " + selectedOrder.CodeLine + "?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }
            try
            {
                using (ChitaiGorodContext db = new ChitaiGorodContext())
                {
                    var order = db.Orders.FirstOrDefault(o => o.Id == selectedOrder.Id);
                    if (order == null)
                    {
                        MessageBox.Show("Заказ уже удален. Обновите список.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        LoadOrders();
                        return;
                    }
                    // Сначала удаляем строки заказа, чтобы не осталось связей.
                    List<OrderItem> items = db.OrderItems.Where(item => item.OrderId == order.Id).ToList();
                    foreach (OrderItem item in items)
                    {
                        db.OrderItems.Remove(item);
                    }
                    db.Orders.Remove(order);
                    db.SaveChanges();
                }
                MessageBox.Show("Заказ удален.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить заказ. Проверьте данные и повторите действие.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class OrderRow
    {
        public int Id { get; set; }
        public string CodeLine { get; set; }
        public string StatusLine { get; set; }
        public string AddressLine { get; set; }
        public string OrderDateLine { get; set; }
        public string DeliveryDateLine { get; set; }

        public OrderRow()
        {
            CodeLine = "";
            StatusLine = "";
            AddressLine = "";
            OrderDateLine = "";
            DeliveryDateLine = "";
        }
    }
}

