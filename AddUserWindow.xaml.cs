using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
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


namespace ivashchenko
{
    /// <summary>
    /// Interaction logic for AddUserWindow.xaml
    /// </summary>
    public partial class AddUserWindow : Window
    {
        internal Users NewUser { get; private set; }
        public AddUserWindow()
        {
            InitializeComponent();
            NewUser = null;
        }

        private void AddUserButton_Click(object sender, RoutedEventArgs e)
        {
            string firstName = FName_user.Text.Trim();
            string lastName = LName_user.Text.Trim();
            string username = Username.Text.Trim();
            string password = Password.Password;
            string role = ((ComboBoxItem)RoleComboBox.SelectedItem)?.Content.ToString();

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) ||
                string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(role))

            {
                MessageBox.Show("Заполните все поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Пароль должен содержать минимум 4 символа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var newUser = new Users
                    {
                        firstname = firstName,
                        lastname = lastName,
                        username = username,
                        password = password,
                        role = role,
                        IsFirstLogin = true,
                        IsLocked = false,
                        FailedLoginAttempts = 0,
                    };

            NewUser = newUser;
            MessageBox.Show($"Пользователь {username} успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            this.Close();



        }
    }
}
