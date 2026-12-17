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
    public partial class ComponentSelectWindow : Window
    {
        public KP_Components SelectedComponent { get; private set; }
        public int SelectedQuantity { get; private set; }

        public ComponentSelectWindow()
        {
            InitializeComponent();

            LoadCategories();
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
                int categoryId = CategoryFilterComboBox.SelectedValue == null ? 0 : Convert.ToInt32(CategoryFilterComboBox.SelectedValue);

                var components = App.Context.KP_Components
                    .Where(x => (categoryId == 0 || x.CategoryID == categoryId)
                             && (x.Name.ToLower().Contains(searchText)
                             || (x.Specs ?? "").ToLower().Contains(searchText)))
                    .OrderBy(x => x.Name)
                    .ToList();

                ComponentsDataGrid.ItemsSource = components;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить комплектующие:\n" + ex.Message, "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CategoryFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                LoadComponents();
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded)
            {
                LoadComponents();
            }
        }

        private void SelectButton_Click(object sender, RoutedEventArgs e)
        {
            KP_Components selectedComponent = ComponentsDataGrid.SelectedItem as KP_Components;
            int quantity;

            if (selectedComponent == null)
            {
                MessageBox.Show("Выберите комплектующее из списка.", "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text.Trim(), out quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите целое положительное количество.", "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityTextBox.Focus();
                QuantityTextBox.SelectAll();
                return;
            }

            int stockQuantity = selectedComponent.StockQuantity ?? 0;

            if (quantity > stockQuantity)
            {
                MessageBox.Show("На складе доступно: " + stockQuantity + " шт.", "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SelectedComponent = selectedComponent;
            SelectedQuantity = quantity;

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}