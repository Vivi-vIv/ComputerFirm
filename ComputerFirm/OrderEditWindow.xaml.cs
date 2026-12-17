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
using System.Windows.Shapes;



namespace ComputerFirm
{
    public partial class OrderEditWindow : Window
    {
        private KP_Orders _order;
        private List<OrderItemView> _orderItems;
        private Dictionary<int, int> _originalQuantities;

        public OrderEditWindow(KP_Orders order)
        {
            InitializeComponent();

            _order = order;
            _orderItems = new List<OrderItemView>();
            _originalQuantities = new Dictionary<int, int>();

            LoadClients();

            if (_order == null)
            {
                DueDatePicker.SelectedDate = DateTime.Today.AddDays(7);
            }
            else
            {
                LoadOrder();
            }

            RefreshOrderItems();
        }

        private void LoadClients()
        {
            ClientComboBox.ItemsSource = App.Context.KP_Clients
                .OrderBy(x => x.FullName)
                .ToList();
        }

        private void LoadOrder()
        {
            Title = "Изменение заказа";
            WindowTitleText.Text = "Карточка заказа № " + _order.OrderID;
            WindowHintText.Text = "Измените данные заказа и состав конфигурации";
            ClientComboBox.SelectedValue = _order.ClientID;
            DueDatePicker.SelectedDate = _order.DueDate;
            IsPaidCheckBox.IsChecked = _order.IsPaid;
            var savedItems = App.Context.KP_OrderItems
                .Where(x => x.OrderID == _order.OrderID)
                .OrderBy(x => x.OrderItemID)
                .ToList();
            foreach (KP_OrderItems savedItem in savedItems)
            {
                if (savedItem.KP_Components == null || !savedItem.ComponentID.HasValue)
                {
                    continue;
                }
                int componentId = savedItem.ComponentID.Value;
                _orderItems.Add(new OrderItemView
                {
                    ComponentID = componentId,
                    ComponentName = savedItem.KP_Components.Name,
                    CategoryName = savedItem.KP_Components.KP_Categories == null ? "" : savedItem.KP_Components.KP_Categories.Name,
                    Specs = savedItem.KP_Components.Specs,
                    Price = savedItem.PriceAtOrder,
                    Quantity = savedItem.Quantity
                });
                _originalQuantities[componentId] = savedItem.Quantity;
            }
        }

        private void AddComponentButton_Click(object sender, RoutedEventArgs e)
        {
            ComponentSelectWindow componentSelectWindow = new ComponentSelectWindow();
            componentSelectWindow.Owner = this;
            if (componentSelectWindow.ShowDialog() != true)
            {
                return;
            }
            KP_Components selectedComponent = componentSelectWindow.SelectedComponent;
            int selectedQuantity = componentSelectWindow.SelectedQuantity;
            if (selectedComponent == null || selectedQuantity <= 0)
            {
                return;
            }
            OrderItemView existingItem = _orderItems.FirstOrDefault(x => x.ComponentID == selectedComponent.ComponentID);
            int stockQuantity = selectedComponent.StockQuantity ?? 0;
            int originalQuantity = _originalQuantities.ContainsKey(selectedComponent.ComponentID) ? _originalQuantities[selectedComponent.ComponentID] : 0;
            int availableQuantity = stockQuantity + originalQuantity;
            if (existingItem != null)
            {
                if (existingItem.Quantity + selectedQuantity > availableQuantity)
                {
                    MessageBox.Show("Нельзя добавить больше единиц, чем доступно: " + availableQuantity + ".", "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                existingItem.Quantity += selectedQuantity;
            }
            else
            {
                if (selectedQuantity > availableQuantity)
                {
                    MessageBox.Show("На складе доступно: " + availableQuantity + " шт.", "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                _orderItems.Add(new OrderItemView
                {
                    ComponentID = selectedComponent.ComponentID,
                    ComponentName = selectedComponent.Name,
                    CategoryName = selectedComponent.KP_Categories == null ? "" : selectedComponent.KP_Categories.Name,
                    Specs = selectedComponent.Specs,
                    Price = selectedComponent.RetailPrice,
                    Quantity = selectedQuantity
                });
            }

            RefreshOrderItems();
        }

        private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
        {
            OrderItemView selectedItem = OrderItemsDataGrid.SelectedItem as OrderItemView;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите позицию для удаления.", "Заказ", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            _orderItems.Remove(selectedItem);
            RefreshOrderItems();
        }

        private void RefreshOrderItems()
        {
            OrderItemsDataGrid.ItemsSource = null;
            OrderItemsDataGrid.ItemsSource = _orderItems;
            decimal totalAmount = _orderItems.Sum(x => x.Total);
            TotalAmountText.Text = totalAmount.ToString("N2") + " ₽";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента.", "Заказ", MessageBoxButton.OK, MessageBoxImage.Warning);
                ClientComboBox.Focus();
                return;
            }

            if (DueDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Укажите срок изготовления.", "Заказ", MessageBoxButton.OK, MessageBoxImage.Warning);
                DueDatePicker.Focus();
                return;
            }

            if (DueDatePicker.SelectedDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Срок изготовления не может быть раньше текущей даты.", "Заказ", MessageBoxButton.OK, MessageBoxImage.Warning);
                DueDatePicker.Focus();
                return;
            }

            if (_orderItems.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одно комплектующее в заказ.", "Заказ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            foreach (OrderItemView item in _orderItems)
            {
                KP_Components component = App.Context.KP_Components.FirstOrDefault(x => x.ComponentID == item.ComponentID);

                if (component == null)
                {
                    MessageBox.Show("Комплектующее «" + item.ComponentName + "» не найдено в базе.", "Заказ", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int stockQuantity = component.StockQuantity ?? 0;
                int originalQuantity = _originalQuantities.ContainsKey(item.ComponentID) ? _originalQuantities[item.ComponentID] : 0;
                int availableQuantity = stockQuantity + originalQuantity;

                if (item.Quantity > availableQuantity)
                {
                    MessageBox.Show("Недостаточно комплектующего на складе: " + item.ComponentName + ".", "Заказ", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            try
            {
                if (_order == null)
                {
                    _order = new KP_Orders();
                    _order.OrderDate = DateTime.Now;
                    _order.Status = "Новый";
                    App.Context.KP_Orders.Add(_order);
                }
                _order.ClientID = Convert.ToInt32(ClientComboBox.SelectedValue);
                _order.DueDate = DueDatePicker.SelectedDate.Value;
                _order.IsPaid = IsPaidCheckBox.IsChecked == true;
                _order.TotalAmount = _orderItems.Sum(x => x.Total);
                var oldItems = App.Context.KP_OrderItems
                    .Where(x => x.OrderID == _order.OrderID)
                    .ToList();
                foreach (KP_OrderItems oldItem in oldItems)
                {
                    if (oldItem.ComponentID.HasValue)
                    {
                        KP_Components oldComponent = App.Context.KP_Components.FirstOrDefault(x => x.ComponentID == oldItem.ComponentID.Value);

                        if (oldComponent != null)
                        {
                            oldComponent.StockQuantity = (oldComponent.StockQuantity ?? 0) + oldItem.Quantity;
                        }
                    }
                    App.Context.KP_OrderItems.Remove(oldItem);
                }
                foreach (OrderItemView item in _orderItems)
                {
                    KP_Components component = App.Context.KP_Components.FirstOrDefault(x => x.ComponentID == item.ComponentID);
                    component.StockQuantity = (component.StockQuantity ?? 0) - item.Quantity;
                    KP_OrderItems orderItem = new KP_OrderItems();
                    orderItem.ComponentID = item.ComponentID;
                    orderItem.Quantity = item.Quantity;
                    orderItem.PriceAtOrder = item.Price;
                    orderItem.LineTotal = item.Total;
                    _order.KP_OrderItems.Add(orderItem);
                }
                App.Context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить заказ:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PrintSpecificationButton_Click(object sender, RoutedEventArgs e)
        {
            if (_order == null)
            {
                MessageBox.Show("Сначала сохраните заказ, затем можно будет сформировать спецификацию.", "Спецификация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            SpecificationWindow specificationWindow = new SpecificationWindow(_order);
            specificationWindow.Owner = this;
            specificationWindow.ShowDialog();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private class OrderItemView
        {
            public int ComponentID { get; set; }
            public string ComponentName { get; set; }
            public string CategoryName { get; set; }
            public string Specs { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }

            public decimal Total
            {
                get
                {
                    return Price * Quantity;
                }
            }
        }
    }
}