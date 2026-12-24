using System.Windows;

namespace University
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            LoginBox.Focus();
        }

        private void Enter_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string pass = PassBox.Password;
            Window next = null;

            if (login == "admin" && pass == "123") next = new AdminWindow();
            if (login == "dean" && pass == "456") next = new DeanWindow();
            if (login == "prep" && pass == "789") next = new TeacherWindow();

            if (next == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }
            next.Show();
            Close();
        }
    }
}
