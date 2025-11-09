using System.Windows;

namespace ivashchenko
{
    /// <summary>
    /// Interaction logic for AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var addUserWindow = new AddUserWindow();
            addUserWindow.Owner = this;

            
            bool? result = addUserWindow.ShowDialog();

            
            if (result == true)
            {
               
                Users newUser = addUserWindow.NewUser;

                
            }
        }
    }
}
