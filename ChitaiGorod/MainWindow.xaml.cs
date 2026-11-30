using ChitaiGorod.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;

namespace ChitaiGorod
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordTextBox.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Вход", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (ChitaiGorodContext db = new ChitaiGorodContext())
                {
                    var user = db.Users.Include(u => u.Roles).FirstOrDefault(u => u.Login == login && u.Password == password);

                    if (user == null)
                    {
                        MessageBox.Show("Неверный логин или пароль. Проверьте введенные данные.", "Вход", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    string fullName = user.Lastname + " " + user.Name + " " + user.Surname;

                    CatalogWindow catalogWindow = new CatalogWindow(user.Roles.Name, fullName);
                    catalogWindow.Show();
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к базе данных. Проверьте подключение и повторите попытку.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            CatalogWindow catalogWindow = new CatalogWindow("Гость", "Гость");
            catalogWindow.Show();
            Close();
        }
    }
}
