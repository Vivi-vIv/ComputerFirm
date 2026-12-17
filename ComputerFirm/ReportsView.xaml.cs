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
    public partial class ReportsView : Page
    {
        public ReportsView()
        {
            InitializeComponent();
        }

        private void ReportsView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                var orders = App.Context.KP_Orders
                    .OrderByDescending(x => x.OrderDate)
                    .ToList();

                List<OrderFilterItem> orderList = new List<OrderFilterItem>();

                orderList.Add(new OrderFilterItem
                {
                    OrderID = 0,
                    DisplayText = "Выберите заказ"
                });

                foreach (KP_Orders order in orders)
                {
                    string clientName = order.KP_Clients == null ? "Клиент не указан" : order.KP_Clients.FullName;

                    orderList.Add(new OrderFilterItem
                    {
                        OrderID = order.OrderID,
                        DisplayText = "Заказ № " + order.OrderID + " — " + clientName
                    });
                }

                OrderFilterComboBox.ItemsSource = orderList;
                OrderFilterComboBox.SelectedValue = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить список заказов:\n" + ex.Message, "Печатные формы", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private KP_Orders GetSelectedOrder()
        {
            int selectedOrderId = OrderFilterComboBox.SelectedValue == null ? 0 : Convert.ToInt32(OrderFilterComboBox.SelectedValue);

            if (selectedOrderId == 0)
            {
                MessageBox.Show("Выберите заказ.", "Печатные формы", MessageBoxButton.OK, MessageBoxImage.Information);
                return null;
            }

            KP_Orders selectedOrder = App.Context.KP_Orders
                .FirstOrDefault(x => x.OrderID == selectedOrderId);

            if (selectedOrder == null)
            {
                MessageBox.Show("Выбранный заказ не найден.", "Печатные формы", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return selectedOrder;
        }

        private void InvoiceButton_Click(object sender, RoutedEventArgs e)
        {
            KP_Orders selectedOrder = GetSelectedOrder();

            if (selectedOrder == null)
            {
                return;
            }

            InvoiceWindow invoiceWindow = new InvoiceWindow(selectedOrder);
            invoiceWindow.Owner = Window.GetWindow(this);
            invoiceWindow.ShowDialog();
        }

        private void SpecificationButton_Click(object sender, RoutedEventArgs e)
        {
            KP_Orders selectedOrder = GetSelectedOrder();

            if (selectedOrder == null)
            {
                return;
            }

            SpecificationWindow specificationWindow = new SpecificationWindow(selectedOrder);
            specificationWindow.Owner = Window.GetWindow(this);
            specificationWindow.ShowDialog();
        }

        private class OrderFilterItem
        {
            public int OrderID { get; set; }
            public string DisplayText { get; set; }
        }
    }
}