using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP01_01_Shoes.Pages
{
    /// <summary>
    /// Страница входа пользователя и перехода в гостевой режим.
    /// </summary>
    public partial class AuthPage : Page
    {
        /// <summary>
        /// Инициализирует страницу авторизации.
        /// </summary>
        public AuthPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MBHelper.ShowWarning("Введите логин и пароль.");
                return;
            }

            try
            {
                User user = Core.context.Users
                    .Include(u => u.Role)
                    .FirstOrDefault(u => u.Login == login && u.Password == password);

                if (user == null)
                {
                    MBHelper.ShowWarning("Пользователь с такими данными не найден. Проверьте логин и пароль.");
                    return;
                }

                UserInfo.curUser = user;
                UserInfo.isAuth = true;
                NavigationService?.Navigate(new ProductsPage());
            }
            catch (Exception ex)
            {
                MBHelper.ShowError("Не удалось подключиться к базе данных.\n" + ex.GetBaseException().Message);
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            UserInfo.curUser = null;
            UserInfo.isAuth = false;
            NavigationService?.Navigate(new ProductsPage());
        }
    }
}
