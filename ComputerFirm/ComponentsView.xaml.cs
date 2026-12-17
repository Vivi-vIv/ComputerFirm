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
    public partial class ComponentsView : Page
    {
        private bool _isInternalView;
        private KP_Users _currentUser;

        public ComponentsView(KP_Users currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
        }

        private void ComponentsView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCategories();
            SetViewMode();
            LoadComponents();
        }

        private void LoadCategories()
        {
            List<KP_Categories> categories = App.Context.KP_Categories
                .OrderBy(x => x.Name)
                .ToList();
            categories.Insert(0, new KP_Categories
            {
                CategoryID = 0,
                Name = "Все категории"
            });
            CategoryFilterComboBox.ItemsSource = categories;
            CategoryFilterComboBox.SelectedValue = 0;
        }

        private void LoadComponents()
        {
            try
            {
                string searchText = SearchTextBox.Text.Trim().ToLower();
                int selectedCategoryId = CategoryFilterComboBox.SelectedValue == null ? 0 : Convert.ToInt32(CategoryFilterComboBox.SelectedValue);
                var components = App.Context.KP_Components
                    .Where(x => (selectedCategoryId == 0 || x.CategoryID == selectedCategoryId) && (x.Name.ToLower().Contains(searchText) || x.Specs.ToLower().Contains(searchText)))
                    .OrderBy(x => x.Name)
                    .ToList();
                ComponentsDataGrid.ItemsSource = components;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить комплектующие:\n" + ex.Message, "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SetViewMode()
        {
            bool isAdmin = _currentUser != null && _currentUser.Role == "Admin";
            if (!isAdmin)
            {
                ClientViewRadioButton.IsChecked = true;
                InternalViewRadioButton.Visibility = Visibility.Collapsed;
            }
            _isInternalView = isAdmin && InternalViewRadioButton.IsChecked == true;
            WholesalePriceColumn.Visibility = _isInternalView ? Visibility.Visible : Visibility.Collapsed;
            SupplierColumn.Visibility = _isInternalView ? Visibility.Visible : Visibility.Collapsed;
            StockQuantityColumn.Visibility = _isInternalView ? Visibility.Visible : Visibility.Collapsed;
            AddButton.Visibility = _isInternalView ? Visibility.Visible : Visibility.Collapsed;
            EditButton.Visibility = _isInternalView ? Visibility.Visible : Visibility.Collapsed;
            DeleteButton.Visibility = _isInternalView ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ViewRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded)
            {
                return;
            }
            SetViewMode();
            LoadComponents();
        }

        private void CategoryFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded)
            {
                return;
            }
            LoadComponents();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!IsLoaded)
            {
                return;
            }
            LoadComponents();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            ComponentEditWindow componentEditWindow = new ComponentEditWindow(null);
            componentEditWindow.Owner = Window.GetWindow(this);
            if (componentEditWindow.ShowDialog() == true)
            {
                LoadComponents();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            KP_Components selectedComponent = ComponentsDataGrid.SelectedItem as KP_Components;
            if (selectedComponent == null)
            {
                MessageBox.Show("Выберите комплектующее для изменения.", "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            ComponentEditWindow componentEditWindow = new ComponentEditWindow(selectedComponent);
            componentEditWindow.Owner = Window.GetWindow(this);
            if (componentEditWindow.ShowDialog() == true)
            {
                LoadComponents();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            KP_Components selectedComponent = ComponentsDataGrid.SelectedItem as KP_Components;
            if (selectedComponent == null)
            {
                MessageBox.Show("Выберите комплектующее для удаления.", "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            bool componentIsUsed = App.Context.KP_OrderItems.Any(x => x.ComponentID == selectedComponent.ComponentID);
            if (componentIsUsed)
            {
                MessageBox.Show("Нельзя удалить комплектующее, потому что оно используется в заказах.", "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            MessageBoxResult result = MessageBox.Show("Удалить комплектующее «" + selectedComponent.Name + "»?", "Удаление комплектующего", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
            {
                return;
            }
            try
            {
                App.Context.KP_Components.Remove(selectedComponent);
                App.Context.SaveChanges();
                LoadComponents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить комплектующее:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            App.Context = new user57_dbEntities();
            LoadCategories();
            LoadComponents();
        }

        private void ComponentsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_isInternalView && ComponentsDataGrid.SelectedItem != null)
            {
                EditButton_Click(sender, e);
            }
        }
    }
}