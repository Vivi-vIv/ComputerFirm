using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace ComputerFirm
{
    public partial class MainWindow : Window
    {
        private KP_Users _currentUser;

        public string TodayText
        {
            get
            {
                return DateTime.Now.ToString("dd MMMM yyyy г.");
            }
        }

        public MainWindow(KP_Users user)
        {
            InitializeComponent();
            _currentUser = user;
            DataContext = this;
            CurrentUserText.Text = _currentUser.Username + " (" + _currentUser.Role + ")";
            SetRoleAccess();
            OpenOrdersPage();
        }

        private void SetRoleAccess()
        {
            if (_currentUser.Role != "Admin")
            {
                SuppliersButton.Visibility = Visibility.Collapsed;
                CategoriesButton.Visibility = Visibility.Collapsed;
            }
        }

        private void OpenOrdersPage()
        {
            PageTitleText.Text = "Заказы";
            PageHintText.Text = "Просмотр и управление заказами клиентов";
            MainFrame.Navigate(new OrdersView(_currentUser));
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            OpenOrdersPage();
        }

        private void ComponentsButton_Click(object sender, RoutedEventArgs e)
        {
            PageTitleText.Text = "Комплектующие";
            PageHintText.Text = "Каталог и учёт комплектующих";
            MainFrame.Navigate(new ComponentsView(_currentUser));
        }

        private void ClientsButton_Click(object sender, RoutedEventArgs e)
        {
            PageTitleText.Text = "Клиенты";
            PageHintText.Text = "Список клиентов компьютерной фирмы";
            MainFrame.Navigate(new ClientsView());
        }

        private void SuppliersButton_Click(object sender, RoutedEventArgs e)
        {
            PageTitleText.Text = "Поставщики";
            PageHintText.Text = "Управление поставщиками комплектующих";
            MainFrame.Navigate(new SuppliersView());
        }

        private void CategoriesButton_Click(object sender, RoutedEventArgs e)
        {
            PageTitleText.Text = "Категории";
            PageHintText.Text = "Категории комплектующих";
            MainFrame.Navigate(new CategoriesView());
        }

        private void ReportsButton_Click(object sender, RoutedEventArgs e)
        {
            PageTitleText.Text = "Отчёты";
            PageHintText.Text = "Печатные формы и сводная информация";
            MainFrame.Navigate(new ReportsView());
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Выйти из учётной записи?", "Выход", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                Close();
            }
        }
    }
}