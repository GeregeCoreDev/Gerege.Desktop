using System.Windows;

namespace Gerege_Desktop_App.Views
{
    public partial class LoginWindow : Window
    {
        public string ResultUser { get; private set; } = string.Empty;

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            ResultUser = UsernameBox.Text?.Trim() ?? string.Empty;
            this.DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
