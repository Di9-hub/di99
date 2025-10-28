using System;
using System.Collections.Generic;
using System.Data.Entity;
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
    /// Interaction logic for ChangePasswordWindow.xaml
    /// </summary>
    public partial class ChangePasswordWindow : Window
    {
        private string _username;

        
        public ChangePasswordWindow(string username)
        {
            InitializeComponent();
            _username = username;
            Title = $"Смена пароля для пользователя: {username}";
        }

        
        public ChangePasswordWindow() : this("")
        {
        }

        private async void ChangePasswordButton_Click(object sender, RoutedEventArgs e)
        {
            string oldPassword = OldPasswordBox.Password;
            string newPassword = NewPasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            
            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Новый пароль и подтверждение не совпадают", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (newPassword.Length < 4)
            {
                MessageBox.Show("Пароль должен содержать минимум 4 символа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (oldPassword == newPassword)
            {
                MessageBox.Show("Новый пароль должен отличаться от старого", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                using (var context = new IvashchenkoEntities2())
                {
                    
                    string username = !string.IsNullOrEmpty(_username) ? _username : GetCurrentUsername();

                    if (string.IsNullOrEmpty(username))
                    {
                        MessageBox.Show("Не удалось определить пользователя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    var user = await context.Users
                        .Where(u => u.username == username)
                        .FirstOrDefaultAsync();

                    if (user == null)
                    {
                        MessageBox.Show("Пользователь не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    
                    if (user.password != oldPassword)
                    {
                        MessageBox.Show("Старый пароль неверен", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    
                    user.password = newPassword;
                    await context.SaveChangesAsync();

                    MessageBox.Show("Пароль успешно изменен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при смене пароля: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetCurrentUsername()
        {
            if (Owner is MainWindow mainWindow)
            {
                return mainWindow.txtUsername.Text.Trim();
            }
            return null;
        }
    }
}

