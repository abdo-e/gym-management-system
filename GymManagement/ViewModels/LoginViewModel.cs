using System.Windows.Input;
using GymManagement.Helpers;
using GymManagement.Services;

namespace GymManagement.ViewModels
{
    /// <summary>
    /// ViewModel for the login screen.
    /// </summary>
    public class LoginViewModel : BaseViewModel
    {
        private readonly IAuthenticationService _authService;
        private readonly INavigationService _navigationService;
        private readonly MainViewModel _mainViewModel;

        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoading;

        public LoginViewModel(
            IAuthenticationService authService,
            INavigationService navigationService,
            MainViewModel mainViewModel)
        {
            _authService = authService;
            _navigationService = navigationService;
            _mainViewModel = mainViewModel;

            LoginCommand = new RelayCommand(ExecuteLogin, CanExecuteLogin);
        }

        public string Username
        {
            get => _username;
            set
            {
                SetProperty(ref _username, value);
                ErrorMessage = string.Empty;
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                SetProperty(ref _password, value);
                ErrorMessage = string.Empty;
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public ICommand LoginCommand { get; }

        private bool CanExecuteLogin(object? parameter)
        {
            return !string.IsNullOrWhiteSpace(Username) && 
                   !string.IsNullOrWhiteSpace(Password) && 
                   !IsLoading;
        }

        private void ExecuteLogin(object? parameter)
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            try
            {
                if (_authService.Login(Username, Password))
                {
                    // Login successful - update main view model and navigate to dashboard
                    _mainViewModel.OnLoginSuccess();
                    Password = string.Empty;
                }
                else
                {
                    ErrorMessage = "Invalid username or password";
                }
            }
            catch
            {
                ErrorMessage = "An error occurred during login";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
