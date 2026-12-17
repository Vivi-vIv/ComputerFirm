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
using Microsoft.Win32;
using System.Globalization;
using System.IO;


namespace ComputerFirm
{
    public partial class ComponentEditWindow : Window
    {
        private KP_Components _component;
        private string _imagePath;

        public ComponentEditWindow(KP_Components component)
        {
            InitializeComponent();
            _component = component;
            LoadCategories();
            LoadSuppliers();
            if (_component != null)
            {
                Title = "Изменение комплектующего";
                WindowTitleText.Text = "Карточка комплектующего";
                WindowHintText.Text = "Измените данные выбранного комплектующего";
                ComponentNameTextBox.Text = _component.Name;
                CategoryComboBox.SelectedValue = _component.CategoryID;
                SupplierComboBox.SelectedValue = _component.SupplierID;
                SpecificationsTextBox.Text = _component.Specs;
                PurchasePriceTextBox.Text = _component.WholesalePrice.ToString("0.00");
                RetailPriceTextBox.Text = _component.RetailPrice.ToString("0.00");
                StockQuantityTextBox.Text = _component.StockQuantity.HasValue ? _component.StockQuantity.Value.ToString() : "";
                NotesTextBox.Text = _component.Notes;
                _imagePath = _component.ImagePath;
                ShowImage();
            }
        }

        private void LoadCategories()
        {
            CategoryComboBox.ItemsSource = App.Context.KP_Categories.OrderBy(x => x.Name).ToList();
        }

        private void LoadSuppliers()
        {
            SupplierComboBox.ItemsSource = App.Context.KP_Suppliers.OrderBy(x => x.Name).ToList();
        }

        private void ChooseImageButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Выберите изображение комплектующего";
            openFileDialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFileDialog.ShowDialog() == true)
            {
                _imagePath = openFileDialog.FileName;
                ShowImage();
            }
        }

        private void DeleteImageButton_Click(object sender, RoutedEventArgs e)
        {
            _imagePath = null;
            ComponentImage.Source = null;
            NoImageText.Visibility = Visibility.Visible;
        }

        private void ShowImage()
        {
            if (string.IsNullOrWhiteSpace(_imagePath) || !File.Exists(_imagePath))
            {
                ComponentImage.Source = null;
                NoImageText.Visibility = Visibility.Visible;
                return;
            }
            try
            {
                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.UriSource = new Uri(_imagePath, UriKind.Absolute);
                bitmapImage.EndInit();
                bitmapImage.Freeze();
                ComponentImage.Source = bitmapImage;
                NoImageText.Visibility = Visibility.Collapsed;
            }
            catch
            {
                ComponentImage.Source = null;
                NoImageText.Visibility = Visibility.Visible;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string name = ComponentNameTextBox.Text.Trim();
            string specs = SpecificationsTextBox.Text.Trim();
            string notes = NotesTextBox.Text.Trim();
            decimal wholesalePrice;
            decimal retailPrice;
            int stockQuantity;
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название комплектующего.", "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Warning);
                ComponentNameTextBox.Focus();
                return;
            }
            if (CategoryComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию комплектующего.", "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Warning);
                CategoryComboBox.Focus();
                return;
            }
            if (!TryParseDecimal(PurchasePriceTextBox.Text, out wholesalePrice) || wholesalePrice < 0)
            {
                MessageBox.Show("Введите корректную закупочную цену.", "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Warning);
                PurchasePriceTextBox.Focus();
                return;
            }
            if (!TryParseDecimal(RetailPriceTextBox.Text, out retailPrice) || retailPrice < 0)
            {
                MessageBox.Show("Введите корректную розничную цену.", "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Warning);
                RetailPriceTextBox.Focus();
                return;
            }
            if (!int.TryParse(StockQuantityTextBox.Text.Trim(), out stockQuantity) || stockQuantity < 0)
            {
                MessageBox.Show("Введите корректное количество на складе.", "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Warning);
                StockQuantityTextBox.Focus();
                return;
            }
            if (retailPrice < wholesalePrice)
            {
                MessageBox.Show("Розничная цена не может быть меньше закупочной.", "Комплектующие", MessageBoxButton.OK, MessageBoxImage.Warning);
                RetailPriceTextBox.Focus();
                return;
            }
            try
            {
                if (_component == null)
                {
                    _component = new KP_Components();
                    App.Context.KP_Components.Add(_component);
                }
                _component.Name = name;
                _component.CategoryID = Convert.ToInt32(CategoryComboBox.SelectedValue);
                _component.SupplierID = SupplierComboBox.SelectedValue == null ? (int?)null : Convert.ToInt32(SupplierComboBox.SelectedValue);
                _component.Specs = specs;
                _component.WholesalePrice = wholesalePrice;
                _component.RetailPrice = retailPrice;
                _component.StockQuantity = stockQuantity;
                _component.ImagePath = _imagePath;
                _component.Notes = notes;
                _component.LastUpdated = DateTime.Now;
                App.Context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить комплектующее:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool TryParseDecimal(string text, out decimal value)
        {
            string normalizedText = text.Trim().Replace(".", ",");
            return decimal.TryParse(normalizedText, NumberStyles.Number, CultureInfo.CurrentCulture, out value);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}