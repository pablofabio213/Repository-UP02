using ChitaiGorod.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace ChitaiGorod
{
    public partial class OrderEditWindow : Window
    {
        private int orderId;

        public OrderEditWindow(int id)
        {
            InitializeComponent();
            orderId = id;
            if (orderId == 0)
            {
                Title = "Добавление заказа";
                IdLabel.Visibility = Visibility.Collapsed;
                IdTextBox.Visibility = Visibility.Collapsed;
                OrderDatePicker.SelectedDate = DateTime.Today;
            }
            else
            {
                Title = "Изменение заказа";
            }
            try
            {
                LoadLists();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить списки адресов, статусов и пользователей. Проверьте подключение к базе данных.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }
            if (orderId != 0)
            {
                LoadOrder();
            }
        }

        private void LoadLists()
        {
            // Загружаем статусы, адреса и пользователей из базы.
            using (ChitaiGorodContext db = new ChitaiGorodContext())
            {
                StatusComboBox.ItemsSource = db.OrderStatuses.ToList();
                List<UserOption> userOptions = new List<UserOption>();
                var users = db.Users.ToList();
                foreach (User user in users)
                {
                    UserOption option = new UserOption();
                    option.Id = user.Id;
                    option.FullName = user.Lastname + " " + user.Name;
                    if (user.Surname != null)
                    {
                        option.FullName += " " + user.Surname;
                    }
                    userOptions.Add(option);
                }
                UserComboBox.ItemsSource = userOptions;
                List<AddressOption> addressOptions = new List<AddressOption>();
                var addresses = db.Addresses.Include(a => a.Street).ThenInclude(s => s.City).ToList();
                foreach (Address address in addresses)
                {
                    AddressOption option = new AddressOption();
                    option.Id = address.Id;
                    option.AddressText = address.Street.City.Name + ", " + address.Street.Name;
                    if (address.NumberHouse != null)
                    {
                        option.AddressText += ", д. " + address.NumberHouse;
                    }
                    if (address.MailHouse != null)
                    {
                        option.AddressText += ", " + address.MailHouse;
                    }
                    addressOptions.Add(option);
                }
                AddressComboBox.ItemsSource = addressOptions;
            }
            if (StatusComboBox.Items.Count > 0)
            {
                StatusComboBox.SelectedIndex = 0;
            }
            if (AddressComboBox.Items.Count > 0)
            {
                AddressComboBox.SelectedIndex = 0;
            }
            if (UserComboBox.Items.Count > 0)
            {
                UserComboBox.SelectedIndex = 0;
            }
        }

        private void LoadOrder()
        {
            try
            {
                using (ChitaiGorodContext db = new ChitaiGorodContext())
                {
                    var order = db.Orders.FirstOrDefault(o => o.Id == orderId);
                    if (order == null)
                    {
                        MessageBox.Show("Заказ не найден в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        Close();
                        return;
                    }
                    IdTextBox.Text = order.Id.ToString();
                    CodeTextBox.Text = order.CodeTovar;
                    StatusComboBox.SelectedValue = order.StatusId;
                    AddressComboBox.SelectedValue = order.AddressId;
                    UserComboBox.SelectedValue = order.UserId;
                    if (order.DataOrder != null)
                    {
                        OrderDatePicker.SelectedDate = order.DataOrder.Value.ToDateTime(new TimeOnly(0, 0));
                    }
                    if (order.DataDelivery != null)
                    {
                        DeliveryDatePicker.SelectedDate = order.DataDelivery.Value.ToDateTime(new TimeOnly(0, 0));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить заказ. Проверьте подключение к базе данных.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем даты и обязательные поля.
            if (CodeTextBox.Text.Trim() == "")
            {
                MessageBox.Show("Укажите артикул заказа.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (OrderDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату заказа.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (DeliveryDatePicker.SelectedDate != null && DeliveryDatePicker.SelectedDate < OrderDatePicker.SelectedDate)
            {
                MessageBox.Show("Дата доставки не может быть раньше даты заказа.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }            if (StatusComboBox.SelectedValue == null || AddressComboBox.SelectedValue == null || UserComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите статус, адрес и пользователя.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                using (ChitaiGorodContext db = new ChitaiGorodContext())
                {
                    Order order;
                    if (orderId == 0)
                    {
                        order = new Order();
                        db.Orders.Add(order);
                    }
                    else
                    {
                        var foundOrder = db.Orders.FirstOrDefault(o => o.Id == orderId);
                        if (foundOrder == null)
                        {
                            MessageBox.Show("Заказ не найден. Закройте окно и обновите список.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        order = foundOrder;
                    }
                    order.CodeTovar = CodeTextBox.Text.Trim();
                    order.StatusId = (int)StatusComboBox.SelectedValue;
                    order.AddressId = (int)AddressComboBox.SelectedValue;
                    order.UserId = (int)UserComboBox.SelectedValue;
                    order.DataOrder = DateOnly.FromDateTime((DateTime)OrderDatePicker.SelectedDate);
                    if (DeliveryDatePicker.SelectedDate == null)
                    {
                        order.DataDelivery = null;
                    }
                    else
                    {
                        order.DataDelivery = DateOnly.FromDateTime((DateTime)DeliveryDatePicker.SelectedDate);
                    }
                    db.SaveChanges();
                }
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить заказ. Проверьте поля и подключение к базе данных.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class UserOption
    {
        public int Id { get; set; }
        public string FullName { get; set; }

        public UserOption()
        {
            FullName = "";
        }
    }

    public class AddressOption
    {
        public int Id { get; set; }
        public string AddressText { get; set; }

        public AddressOption()
        {
            AddressText = "";
        }
    }
}









