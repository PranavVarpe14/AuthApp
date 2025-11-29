using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AuthApp
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage.Text = "Please enter username and password.";
                ErrorMessage.Visibility = Visibility.Visible;
                return;
            }

            if (DatabaseHelper.ValidateLogin(username, password))
            {
                UserInfo userInfo = DatabaseHelper.GetUserInfo(username);
                if (userInfo != null)
                {
                    MainWindow mainWindow = new MainWindow(userInfo);
                    mainWindow.Show();
                    this.Close();
                }
            }
            else
            {
                ErrorMessage.Text = "Invalid username or password.";
                ErrorMessage.Visibility = Visibility.Visible;
            }
        }

        private void RegisterLink_Click(object sender, MouseButtonEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Show();
            this.Close();
        }
    }
}
