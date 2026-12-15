using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using UP02_01_Shoes.Pages;

namespace UP02_01_Shoes
{
    /// <summary>
    /// Главное окно и общая навигация приложения.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Инициализирует главное окно.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            Page currentPage = MainFrame.Content as Page;
            if (currentPage == null)
                return;

            Title = currentPage.Title;
            bool isAuthorization = currentPage is AuthPage;

            NavigationPanel.Visibility = isAuthorization ? Visibility.Collapsed : Visibility.Visible;
            FullNameTextBlock.Text = isAuthorization
                ? string.Empty
                : UserInfo.curUser?.FullName ?? "Гость";
            OrdersButton.Visibility = !isAuthorization && UserInfo.IsManagerOrAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
                MainFrame.GoBack();
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            if (UserInfo.IsManagerOrAdmin)
                MainFrame.Navigate(new OrdersPage());
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            UserInfo.curUser = null;
            UserInfo.isAuth = false;
            MainFrame.Navigate(new AuthPage());
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Закрыть приложение?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            e.Cancel = result != MessageBoxResult.Yes;
        }
    }
}
