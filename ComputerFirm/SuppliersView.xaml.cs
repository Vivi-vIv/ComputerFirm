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
    public partial class SuppliersView : Page
    {
        public SuppliersView()
        {
            InitializeComponent();
        }

        private void SuppliersView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            try
            {
                string searchText = SearchTextBox.Text.Trim().ToLower();

                var suppliers = App.Context.KP_Suppliers
                    .Where(x => x.Name.ToLower().Contains(searchText)
                             || (x.Contact ?? "").ToLower().Contains(searchText)
                             || (x.Phone ?? "").ToLower().Contains(searchText)
                             || (x.Email ?? "").ToLower().Contains(searchText))
                    .OrderBy(x => x.Name)
                    .ToList();

                SuppliersDataGrid.ItemsSource = suppliers;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить поставщиков:\n" + ex.Message, "Поставщики", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded)
            {
                LoadSuppliers();
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            SupplierEditWindow supplierEditWindow = new SupplierEditWindow(null);
            supplierEditWindow.Owner = Window.GetWindow(this);

            if (supplierEditWindow.ShowDialog() == true)
            {
                LoadSuppliers();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            KP_Suppliers selectedSupplier = SuppliersDataGrid.SelectedItem as KP_Suppliers;

            if (selectedSupplier == null)
            {
                MessageBox.Show("Выберите поставщика для изменения.", "Поставщики", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            SupplierEditWindow supplierEditWindow = new SupplierEditWindow(selectedSupplier);
            supplierEditWindow.Owner = Window.GetWindow(this);

            if (supplierEditWindow.ShowDialog() == true)
            {
                LoadSuppliers();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            KP_Suppliers selectedSupplier = SuppliersDataGrid.SelectedItem as KP_Suppliers;

            if (selectedSupplier == null)
            {
                MessageBox.Show("Выберите поставщика для удаления.", "Поставщики", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            bool supplierIsUsed = App.Context.KP_Components.Any(x => x.SupplierID == selectedSupplier.SupplierID);

            if (supplierIsUsed)
            {
                MessageBox.Show("Нельзя удалить поставщика, потому что к нему привязаны комплектующие.", "Поставщики", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Удалить поставщика «" + selectedSupplier.Name + "»?",
                "Удаление поставщика",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                App.Context.KP_Suppliers.Remove(selectedSupplier);
                App.Context.SaveChanges();

                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить поставщика:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            App.Context = new user57_dbEntities();
            LoadSuppliers();
        }

        private void SuppliersDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SuppliersDataGrid.SelectedItem != null)
            {
                EditButton_Click(sender, e);
            }
        }
    }
}