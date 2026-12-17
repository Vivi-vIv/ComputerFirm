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
    public partial class SupplierEditWindow : Window
    {
        private KP_Suppliers _supplier;

        public SupplierEditWindow(KP_Suppliers supplier)
        {
            InitializeComponent();

            _supplier = supplier;

            if (_supplier != null)
            {
                Title = "Изменение поставщика";
                WindowTitleText.Text = "Карточка поставщика";
                WindowHintText.Text = "Измените данные выбранного поставщика";

                NameTextBox.Text = _supplier.Name;
                ContactTextBox.Text = _supplier.Contact;
                PhoneTextBox.Text = _supplier.Phone;
                EmailTextBox.Text = _supplier.Email;
                WebsiteTextBox.Text = _supplier.Website;
                AddressTextBox.Text = _supplier.Address;
                NotesTextBox.Text = _supplier.Notes;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string contact = ContactTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string website = WebsiteTextBox.Text.Trim();
            string address = AddressTextBox.Text.Trim();
            string notes = NotesTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите наименование поставщика.", "Поставщики", MessageBoxButton.OK, MessageBoxImage.Warning);
                NameTextBox.Focus();
                return;
            }

            bool nameExists = App.Context.KP_Suppliers.Any(x => x.Name.ToLower() == name.ToLower() && (_supplier == null || x.SupplierID != _supplier.SupplierID));

            if (nameExists)
            {
                MessageBox.Show("Поставщик с таким наименованием уже существует.", "Поставщики", MessageBoxButton.OK, MessageBoxImage.Warning);
                NameTextBox.Focus();
                return;
            }

            try
            {
                if (_supplier == null)
                {
                    _supplier = new KP_Suppliers();
                    App.Context.KP_Suppliers.Add(_supplier);
                }

                _supplier.Name = name;
                _supplier.Contact = contact;
                _supplier.Phone = phone;
                _supplier.Email = email;
                _supplier.Website = website;
                _supplier.Address = address;
                _supplier.Notes = notes;

                App.Context.SaveChanges();

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить поставщика:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}