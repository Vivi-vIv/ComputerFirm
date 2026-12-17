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
using System.IO;



namespace ComputerFirm
{
    public partial class ClientEditWindow : Window
    {
        private KP_Clients _client;
        private string _photoPath;

        public ClientEditWindow(KP_Clients client)
        {
            InitializeComponent();

            _client = client;

            if (_client != null)
            {
                Title = "Изменение клиента";
                WindowTitleText.Text = "Карточка клиента";
                WindowHintText.Text = "Измените данные выбранного клиента";
                FullNameTextBox.Text = _client.FullName;
                PhoneTextBox.Text = _client.Phone;
                EmailTextBox.Text = _client.Email;
                AddressTextBox.Text = _client.Address;
                NotesTextBox.Text = _client.Notes;
                _photoPath = _client.PhotoPath;
                ShowPhoto();
            }
        }

        private void ChoosePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Выберите фотографию клиента";
            openFileDialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFileDialog.ShowDialog() == true)
            {
                _photoPath = openFileDialog.FileName;
                ShowPhoto();
            }
        }

        private void DeletePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            _photoPath = null;
            ClientImage.Source = null;
            NoPhotoText.Visibility = Visibility.Visible;
        }

        private void ShowPhoto()
        {
            if (string.IsNullOrWhiteSpace(_photoPath) || !File.Exists(_photoPath))
            {
                ClientImage.Source = null;
                NoPhotoText.Visibility = Visibility.Visible;
                return;
            }
            try
            {
                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.UriSource = new Uri(_photoPath, UriKind.Absolute);
                bitmapImage.EndInit();
                bitmapImage.Freeze();
                ClientImage.Source = bitmapImage;
                NoPhotoText.Visibility = Visibility.Collapsed;
            }
            catch
            {
                ClientImage.Source = null;
                NoPhotoText.Visibility = Visibility.Visible;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string address = AddressTextBox.Text.Trim();
            string notes = NotesTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Введите ФИО клиента или название организации.", "Клиенты", MessageBoxButton.OK, MessageBoxImage.Warning);
                FullNameTextBox.Focus();
                return;
            }
            try
            {
                if (_client == null)
                {
                    _client = new KP_Clients();
                    _client.CreatedDate = DateTime.Now;
                    App.Context.KP_Clients.Add(_client);
                }
                _client.FullName = fullName;
                _client.Phone = phone;
                _client.Email = email;
                _client.Address = address;
                _client.Notes = notes;
                _client.PhotoPath = _photoPath;
                App.Context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить данные клиента:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}