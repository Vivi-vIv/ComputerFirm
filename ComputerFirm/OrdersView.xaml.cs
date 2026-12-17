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
    public partial class OrdersView : Page
    {
        private KP_Users _currentUser;

        public OrdersView(KP_Users currentUser)
        {
            InitializeComponent();

            _currentUser = currentUser;
        }

        private void OrdersView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadClients();
            LoadOrders();
        }

        private void LoadClients()
        {
            List<KP_Clients> clients = App.Context.KP_Clients
                .OrderBy(x => x.FullName)
                .ToList();

            clients.Insert(0, new KP_Clients
            {
                ClientID = 0,
                FullName = "Все клиенты"
            });

            ClientFilterComboBox.ItemsSource = clients;
            ClientFilterComboBox.SelectedValue = 0;
        }

        private void LoadOrders()
        {
            try
            {
                string searchText = SearchTextBox.Text.Trim().ToLower();

                int selectedClientId = ClientFilterComboBox.SelectedValue == null
                    ? 0
                    : Convert.ToInt32(ClientFilterComboBox.SelectedValue);

                DateTime? dueDate = DueDateFilter.SelectedDate;

                string paymentFilter = PaymentFilterComboBox.SelectedItem is ComboBoxItem selectedPaymentItem
                    ? selectedPaymentItem.Content.ToString()
                    : "Все";

                var orders = App.Context.KP_Orders
                    .Where(x => (selectedClientId == 0 || x.ClientID == selectedClientId)
                             && (!dueDate.HasValue || x.DueDate == dueDate.Value)
                             && (paymentFilter == "Все"
                                 || (paymentFilter == "Оплачено" && x.IsPaid)
                                 || (paymentFilter == "Не оплачено" && !x.IsPaid))
                             && (x.OrderID.ToString().Contains(searchText)
                                 || (x.KP_Clients.FullName ?? "").ToLower().Contains(searchText)
                                 || x.KP_OrderItems.Any(item => (item.KP_Components.Name ?? "").ToLower().Contains(searchText))))
                    .OrderByDescending(x => x.OrderDate)
                    .ToList();

                OrdersDataGrid.ItemsSource = orders.Select(x => new OrderView
                {
                    Order = x,
                    OrderID = x.OrderID,
                    ClientName = x.KP_Clients == null ? "Не указан" : x.KP_Clients.FullName,
                    OrderDate = x.OrderDate,
                    DueDate = x.DueDate,
                    PaymentText = x.IsPaid ? "Оплачено" : "Не оплачено",
                    Status = x.Status,
                    TotalAmount = x.TotalAmount
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить заказы:\n" + ex.Message, "Заказы", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilterButton_Click(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded)
            {
                LoadOrders();
            }
        }

        private void CreateOrderButton_Click(object sender, RoutedEventArgs e)
        {
            OrderEditWindow orderEditWindow = new OrderEditWindow(null);
            orderEditWindow.Owner = Window.GetWindow(this);

            if (orderEditWindow.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void EditOrderButton_Click(object sender, RoutedEventArgs e)
        {
            OrderView selectedOrderView = OrdersDataGrid.SelectedItem as OrderView;

            if (selectedOrderView == null)
            {
                MessageBox.Show("Выберите заказ для изменения.", "Заказы", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            OrderEditWindow orderEditWindow = new OrderEditWindow(selectedOrderView.Order);
            orderEditWindow.Owner = Window.GetWindow(this);

            if (orderEditWindow.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
        {
            OrderView selectedOrderView = OrdersDataGrid.SelectedItem as OrderView;

            if (selectedOrderView == null)
            {
                MessageBox.Show("Выберите заказ для удаления.", "Заказы", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Удалить заказ № " + selectedOrderView.OrderID + "?",
                "Удаление заказа",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                KP_Orders order = App.Context.KP_Orders.FirstOrDefault(x => x.OrderID == selectedOrderView.OrderID);

                if (order == null)
                {
                    MessageBox.Show("Заказ не найден.", "Заказы", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var orderItems = App.Context.KP_OrderItems
                    .Where(x => x.OrderID == order.OrderID)
                    .ToList();

                foreach (KP_OrderItems item in orderItems)
                {
                    if (item.ComponentID.HasValue)
                    {
                        KP_Components component = App.Context.KP_Components.FirstOrDefault(x => x.ComponentID == item.ComponentID.Value);

                        if (component != null)
                        {
                            component.StockQuantity = (component.StockQuantity ?? 0) + item.Quantity;
                        }
                    }

                    App.Context.KP_OrderItems.Remove(item);
                }

                App.Context.KP_Orders.Remove(order);
                App.Context.SaveChanges();

                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить заказ:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void InvoiceButton_Click(object sender, RoutedEventArgs e)
        {
            OrderView selectedOrderView = OrdersDataGrid.SelectedItem as OrderView;

            if (selectedOrderView == null)
            {
                MessageBox.Show("Выберите заказ для формирования счёта.", "Счёт", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            InvoiceWindow invoiceWindow = new InvoiceWindow(selectedOrderView.Order);
            invoiceWindow.Owner = Window.GetWindow(this);
            invoiceWindow.ShowDialog();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            App.Context = new user57_dbEntities();

            LoadClients();
            LoadOrders();
        }

        private void OrdersDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem != null)
            {
                EditOrderButton_Click(sender, e);
            }
        }

        private class OrderView
        {
            public KP_Orders Order { get; set; }
            public int OrderID { get; set; }
            public string ClientName { get; set; }
            public DateTime OrderDate { get; set; }
            public DateTime DueDate { get; set; }
            public string PaymentText { get; set; }
            public string Status { get; set; }
            public decimal TotalAmount { get; set; }
        }
    }
}