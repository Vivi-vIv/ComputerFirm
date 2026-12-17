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
    public partial class CategoryEditWindow : Window
    {
        private KP_Categories _category;

        public CategoryEditWindow(KP_Categories category)
        {
            InitializeComponent();
            _category = category;
            if (_category != null)
            {
                Title = "Изменение категории";
                WindowTitleText.Text = "Изменение категории";
                WindowHintText.Text = "Измените данные категории комплектующих";
                CategoryNameTextBox.Text = _category.Name;
                DescriptionTextBox.Text = _category.Description;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string categoryName = CategoryNameTextBox.Text.Trim();
            string description = DescriptionTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                MessageBox.Show("Введите название категории.", "Категории", MessageBoxButton.OK, MessageBoxImage.Warning);
                CategoryNameTextBox.Focus();
                return;
            }
            bool categoryExists = App.Context.KP_Categories.Any(x => x.Name.ToLower() == categoryName.ToLower() && (_category == null || x.CategoryID != _category.CategoryID));
            if (categoryExists)
            {
                MessageBox.Show("Категория с таким названием уже существует.", "Категории", MessageBoxButton.OK, MessageBoxImage.Warning);
                CategoryNameTextBox.Focus();
                return;
            }
            try
            {
                if (_category == null)
                {
                    _category = new KP_Categories();
                    _category.Name = categoryName;
                    _category.Description = description;
                    App.Context.KP_Categories.Add(_category);
                }
                else
                {
                    _category.Name = categoryName;
                    _category.Description = description;
                }
                App.Context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить категорию:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}