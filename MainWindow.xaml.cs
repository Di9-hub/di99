using System;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;


namespace ivashchenko
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль");
                return;
            }

            try
            {
                using (var context = new IvashchenkoEntities2())
                {
                    var user = await context.Users
                        .Where(u => u.username == username)
                        .FirstOrDefaultAsync();

                    if (user == null)
                    {
                        MessageBox.Show("Такого пользователя не существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    
                    if (user.IsLocked is bool isLocked && isLocked)
                    {
                        MessageBox.Show("Вы заблокированы. Обратитесь к администратору.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    
                    if (user.role == "admin" && user.Last_login is DateTime lastLogin)
                    {
                        if ((DateTime.Now - lastLogin).TotalDays > 30)
                        {
                            user.IsLocked = true;
                            await context.SaveChangesAsync();
                            MessageBox.Show("Вы заблокированы. Обратитесь к администратору.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }

                    
                    if (user.password == password)
                    {
                        user.LastLoginDate = DateTime.Now;
                        user.FailedLoginAttempts = 0;
                        await context.SaveChangesAsync();
                        MessageBox.Show("Вы успешно авторизовались", "Ура!", MessageBoxButton.OK, MessageBoxImage.Information);

                        
                        OpenMainApplicationWindow(user);
                    }
                    else
                    {
                        user.FailedLoginAttempts++;
                        if (user.FailedLoginAttempts == 5)
                        {
                            user.IsLocked = true;
                            MessageBox.Show($"Вы заблокированы. Обратитесь к администратору.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        else
                        {
                            int attemptsLeft = 3 - (user.FailedLoginAttempts ?? 0);
                            MessageBox.Show($"Неправильный пароль. Осталось попыток {attemptsLeft}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        await context.SaveChangesAsync();
                    }
                
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            string currentUsername = txtUsername.Text.Trim();

            if (string.IsNullOrEmpty(currentUsername))
            {
                MessageBox.Show("Введите логин для смены пароля", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var changePasswordWindow = new ChangePasswordWindow(currentUsername);
            changePasswordWindow.Owner = this;
            changePasswordWindow.ShowDialog();
        }

        

        
        private void OpenMainApplicationWindow(Users user)
        {
            MessageBox.Show($"Добро пожаловать, {user.username}! Ваша роль: {user.role}",
                          "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);

            ;
        }
    }
}

