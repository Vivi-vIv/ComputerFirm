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
    public partial class ClientsView : Page
    {
        public ClientsView()
        {
            InitializeComponent();
        }

        private void ClientsView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadClients();
        }

        private void LoadClients()
        {
            try
            {
                string searchText = SearchTextBox.Text.Trim().ToLower();
                var clients = App.Context.KP_Clients
                    .Where(x => x.FullName.ToLower().Contains(searchText) || x.Phone.ToLower().Contains(searchText) || x.Email.ToLower().Contains(searchText))
                    .OrderBy(x => x.FullName)
                    .ToList();
                ClientsDataGrid.ItemsSource = clients;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить список клиентов:\n" + ex.Message, "Клиенты", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadClients();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            ClientEditWindow clientEditWindow = new ClientEditWindow(null);
            clientEditWindow.Owner = Window.GetWindow(this);
            if (clientEditWindow.ShowDialog() == true)
            {
                LoadClients();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            KP_Clients selectedClient = ClientsDataGrid.SelectedItem as KP_Clients;
            if (selectedClient == null)
            {
                MessageBox.Show("Выберите клиента для изменения.", "Клиенты", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            ClientEditWindow clientEditWindow = new ClientEditWindow(selectedClient);
            clientEditWindow.Owner = Window.GetWindow(this);
            if (clientEditWindow.ShowDialog() == true)
            {
                LoadClients();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            KP_Clients selectedClient = ClientsDataGrid.SelectedItem as KP_Clients;
            if (selectedClient == null)
            {
                MessageBox.Show("Выберите клиента для удаления.", "Клиенты", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            bool hasOrders = App.Context.KP_Orders.Any(x => x.ClientID == selectedClient.ClientID);
            if (hasOrders)
            {
                MessageBox.Show("Нельзя удалить клиента, потому что у него есть заказы.", "Клиенты", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            MessageBoxResult result = MessageBox.Show("Удалить клиента «" + selectedClient.FullName + "»?", "Удаление клиента", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
            {
                return;
            }
            try
            {
                App.Context.KP_Clients.Remove(selectedClient);
                App.Context.SaveChanges();
                LoadClients();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить клиента:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ViewOrdersButton_Click(object sender, RoutedEventArgs e)
        {
            KP_Clients selectedClient = ClientsDataGrid.SelectedItem as KP_Clients;
            if (selectedClient == null)
            {
                MessageBox.Show("Выберите клиента, чтобы просмотреть его заказы.", "Клиенты", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            MessageBox.Show("Заказы клиента «" + selectedClient.FullName + "» будут показаны на странице заказов.", "Заказы клиента", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            App.Context = new user57_dbEntities();
            LoadClients();
        }

        private void ClientsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem != null)
            {
                EditButton_Click(sender, e);
            }
        }
    }
}