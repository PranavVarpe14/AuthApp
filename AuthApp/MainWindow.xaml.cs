using System.Collections.Generic;
using System.Windows;

namespace AuthApp
{
    public partial class MainWindow : Window
    {
        private UserInfo currentUser;

        public MainWindow(UserInfo userInfo)
        {
            InitializeComponent();
            currentUser = userInfo;
            DisplayUserInfo();
            PopulateDataGrid();
        }

        private void DisplayUserInfo()
        {
            FullNameText.Text = currentUser.FullName;
            UsernameText.Text = currentUser.Username;
            EmailText.Text = currentUser.Email;
            RegisteredText.Text = currentUser.CreatedDate;
            LastLoginText.Text = currentUser.LastLogin ?? "First login";
            GenderText.Text = currentUser.Gender;
            DobText.Text = currentUser.DOB;
        }

        private void PopulateDataGrid()
        {
            List<UserDataRow> userData = new List<UserDataRow>
            {
                new UserDataRow { Field = "Full Name", Value = currentUser.FullName },
                new UserDataRow { Field = "Username", Value = currentUser.Username },
                new UserDataRow { Field = "Email", Value = currentUser.Email },
                new UserDataRow { Field = "Gender", Value = currentUser.Gender },
                new UserDataRow { Field = "Date of Birth", Value = currentUser.DOB },
                new UserDataRow { Field = "Registered", Value = currentUser.CreatedDate },
                new UserDataRow { Field = "Last Login", Value = currentUser.LastLogin ?? "First login" }
            };

            UserDataGrid.ItemsSource = userData;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }

    public class UserDataRow
    {
        public string Field { get; set; }
        public string Value { get; set; }
    }
}