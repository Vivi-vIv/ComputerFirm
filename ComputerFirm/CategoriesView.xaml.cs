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
    public partial class CategoriesView : Page
    {
        public CategoriesView()
        {
            InitializeComponent();
            LoadCategories();
        }

        private void LoadCategories()
        {
            try
            {
                string searchText = SearchTextBox == null ? "" : SearchTextBox.Text.Trim().ToLower();
                var categories = App.Context.KP_Categories
                    .Where(x => x.Name.ToLower().Contains(searchText) || x.Description.ToLower().Contains(searchText))
                    .OrderBy(x => x.Name)
                    .ToList();
                CategoriesDataGrid.ItemsSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить категории:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadCategories();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            App.Context = new user57_dbEntities();
            LoadCategories();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            CategoryEditWindow categoryEditWindow = new CategoryEditWindow(null);
            categoryEditWindow.ShowDialog();
            LoadCategories();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            KP_Categories selectedCategory = CategoriesDataGrid.SelectedItem as KP_Categories;
            if (selectedCategory == null)
            {
                MessageBox.Show("Выберите категорию для изменения.", "Категории", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            CategoryEditWindow categoryEditWindow = new CategoryEditWindow(selectedCategory);
            categoryEditWindow.ShowDialog();
            LoadCategories();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            KP_Categories selectedCategory = CategoriesDataGrid.SelectedItem as KP_Categories;
            if (selectedCategory == null)
            {
                MessageBox.Show("Выберите категорию для удаления.", "Категории", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            bool categoryIsUsed = App.Context.KP_Components.Any(x => x.CategoryID == selectedCategory.CategoryID);
            if (categoryIsUsed)
            {
                MessageBox.Show("Нельзя удалить категорию, потому что к ней привязаны комплектующие.", "Категории", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            MessageBoxResult result = MessageBox.Show("Удалить категорию «" + selectedCategory.Name + "»?", "Удаление категории", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
            {
                return;
            }
            try
            {
                App.Context.KP_Categories.Remove(selectedCategory);
                App.Context.SaveChanges();
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить категорию:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CategoriesDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (CategoriesDataGrid.SelectedItem != null)
            {
                EditButton_Click(sender, e);
            }
        }
    }
}