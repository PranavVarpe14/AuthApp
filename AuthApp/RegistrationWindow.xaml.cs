using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AuthApp
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text.Trim();
            string username = UsernameTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;
            string gender = (GenderComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            DateTime? dob = DobDatePicker.SelectedDate;

            if (string.IsNullOrWhiteSpace(fullName))
            {
                ShowMessage("Please enter your full name.", "#FF6B6B");
                return;
            }

            if (string.IsNullOrWhiteSpace(username))
            {
                ShowMessage("Please enter a username.", "#FF6B6B");
                return;
            }

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                ShowMessage("Please enter a valid email address.", "#FF6B6B");
                return;
            }

            if (string.IsNullOrWhiteSpace(gender))
            {
                ShowMessage("Please select your gender.", "#FF6B6B");
                return;
            }

            if (!dob.HasValue)
            {
                ShowMessage("Please select your date of birth.", "#FF6B6B");
                return;
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                ShowMessage("Password must be at least 6 characters long.", "#FF6B6B");
                return;
            }

            if (password != confirmPassword)
            {
                ShowMessage("Passwords do not match.", "#FF6B6B");
                return;
            }

            bool success = DatabaseHelper.RegisterUser(username, email, password, fullName, gender, dob.Value);

            if (success)
            {
                ShowMessage("Registration successful! Please login.", "#4CAF50");

                var timer = new System.Windows.Threading.DispatcherTimer();
                timer.Interval = TimeSpan.FromSeconds(1.5);
                timer.Tick += (s, args) =>
                {
                    timer.Stop();
                    LoginWindow loginWindow = new LoginWindow();
                    loginWindow.Show();
                    this.Close();
                };
                timer.Start();
            }
            else
            {
                ShowMessage("Registration failed. Username or email may already exist.", "#FF6B6B");
            }
        }

        private void ShowMessage(string message, string color)
        {
            MessageTextBlock.Text = message;
            MessageTextBlock.Foreground = new System.Windows.Media.SolidColorBrush(
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color));
            MessageTextBlock.Visibility = Visibility.Visible;
        }

        private void LoginLink_Click(object sender, MouseButtonEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}
