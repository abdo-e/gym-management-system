using System.Windows;
using GymManagement.ViewModels;

namespace GymManagement
{
    /// <summary>
    /// Main window code-behind with login handling.
    /// </summary>
    public partial class MainWindow : Window
    {
        private LoginViewModel? _loginViewModel;

        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Sets the login view model for handling authentication.
        /// </summary>
        public void SetLoginViewModel(LoginViewModel loginViewModel)
        {
            _loginViewModel = loginViewModel;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (_loginViewModel == null) return;

            _loginViewModel.Username = UsernameTextBox.Text;
            _loginViewModel.Password = PasswordBox.Password;

            if (_loginViewModel.LoginCommand.CanExecute(null))
            {
                _loginViewModel.LoginCommand.Execute(null);
                
                // Clear password on failed login
                if (!string.IsNullOrEmpty(_loginViewModel.ErrorMessage))
                {
                    ErrorTextBlock.Text = _loginViewModel.ErrorMessage;
                    PasswordBox.Password = string.Empty;
                }
                else
                {
                    ErrorTextBlock.Text = string.Empty;
                    PasswordBox.Password = string.Empty;
                }
            }
        }
    }
}
