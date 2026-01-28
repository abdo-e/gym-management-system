using System.Windows.Input;
using GymManagement.Helpers;
using GymManagement.Services;

namespace GymManagement.ViewModels
{
    /// <summary>
    /// Main ViewModel for the application shell with navigation and authentication.
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        private readonly INavigationService _navigationService;
        private readonly IAuthenticationService _authService;
        private readonly DashboardViewModel _dashboardViewModel;
        private readonly MembersViewModel _membersViewModel;
        private readonly MembershipPlansViewModel _plansViewModel;
        private readonly PaymentsViewModel _paymentsViewModel;
        private readonly AttendanceViewModel _attendanceViewModel;
        private readonly AdminsViewModel _adminsViewModel;
        private readonly ProgressTrackingViewModel _progressViewModel;

        private BaseViewModel? _currentView;
        private bool _isLoggedIn;
        private string _currentUserName = string.Empty;
        private string _currentUserRole = string.Empty;

        public MainViewModel(
            INavigationService navigationService,
            IAuthenticationService authService,
            DashboardViewModel dashboardViewModel,
            MembersViewModel membersViewModel,
            MembershipPlansViewModel plansViewModel,
            PaymentsViewModel paymentsViewModel,
            AttendanceViewModel attendanceViewModel,
            AdminsViewModel adminsViewModel,
            ProgressTrackingViewModel progressViewModel)
        {
            _navigationService = navigationService;
            _authService = authService;
            _dashboardViewModel = dashboardViewModel;
            _membersViewModel = membersViewModel;
            _plansViewModel = plansViewModel;
            _paymentsViewModel = paymentsViewModel;
            _attendanceViewModel = attendanceViewModel;
            _adminsViewModel = adminsViewModel;
            _progressViewModel = progressViewModel;

            // Navigation commands
            NavigateToDashboardCommand = new RelayCommand(_ => NavigateTo(_dashboardViewModel));
            NavigateToMembersCommand = new RelayCommand(_ => NavigateTo(_membersViewModel));
            NavigateToPlansCommand = new RelayCommand(_ => NavigateTo(_plansViewModel));
            NavigateToPaymentsCommand = new RelayCommand(_ => NavigateTo(_paymentsViewModel));
            NavigateToAttendanceCommand = new RelayCommand(_ => NavigateTo(_attendanceViewModel));
            NavigateToProgressCommand = new RelayCommand(_ => NavigateTo(_progressViewModel));
            NavigateToAdminsCommand = new RelayCommand(_ => NavigateTo(_adminsViewModel), _ => _authService.IsAdmin);
            LogoutCommand = new RelayCommand(_ => Logout());
        }

        public BaseViewModel? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public bool IsLoggedIn
        {
            get => _isLoggedIn;
            set => SetProperty(ref _isLoggedIn, value);
        }

        public string CurrentUserName
        {
            get => _currentUserName;
            set => SetProperty(ref _currentUserName, value);
        }

        public string CurrentUserRole
        {
            get => _currentUserRole;
            set => SetProperty(ref _currentUserRole, value);
        }

        public bool IsAdmin => _authService.IsAdmin;

        // Navigation commands
        public ICommand NavigateToDashboardCommand { get; }
        public ICommand NavigateToMembersCommand { get; }
        public ICommand NavigateToPlansCommand { get; }
        public ICommand NavigateToPaymentsCommand { get; }
        public ICommand NavigateToAttendanceCommand { get; }
        public ICommand NavigateToProgressCommand { get; }
        public ICommand NavigateToAdminsCommand { get; }
        public ICommand LogoutCommand { get; }

        private void NavigateTo(BaseViewModel viewModel)
        {
            CurrentView = viewModel;
        }

        /// <summary>
        /// Called after successful login to initialize the main view.
        /// </summary>
        public void OnLoginSuccess()
        {
            IsLoggedIn = true;
            CurrentUserName = _authService.CurrentUser?.FullName ?? _authService.CurrentUser?.Username ?? "";
            CurrentUserRole = _authService.CurrentUser?.Role ?? "";
            OnPropertyChanged(nameof(IsAdmin));
            
            // Navigate to dashboard
            NavigateTo(_dashboardViewModel);
        }

        private void Logout()
        {
            _authService.Logout();
            IsLoggedIn = false;
            CurrentView = null;
            CurrentUserName = string.Empty;
            CurrentUserRole = string.Empty;
        }
    }
}
