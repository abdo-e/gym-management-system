using System.Collections.ObjectModel;
using System.Windows.Input;
using GymManagement.Helpers;
using GymManagement.Models;
using GymManagement.Services;

namespace GymManagement.ViewModels
{
    /// <summary>
    /// ViewModel for admin account management with role-based access.
    /// </summary>
    public class AdminsViewModel : BaseViewModel
    {
        private readonly IAdminService _adminService;
        private readonly IAuthenticationService _authService;

        private Admin? _selectedAdmin;
        private bool _isEditing;
        private Admin _editingAdmin = new();
        private string _newPassword = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _errorMessage = string.Empty;

        public AdminsViewModel(IAdminService adminService, IAuthenticationService authService)
        {
            _adminService = adminService;
            _authService = authService;

            Admins = new ObservableCollection<Admin>();

            // Commands
            AddCommand = new RelayCommand(_ => StartAdd(), _ => CanManageAdmins);
            EditCommand = new RelayCommand(_ => StartEdit(), _ => SelectedAdmin != null && CanManageAdmins);
            DeleteCommand = new RelayCommand(_ => DeleteAdmin(), _ => SelectedAdmin != null && CanDeleteAdmin);
            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => CancelEdit());
            ChangePasswordCommand = new RelayCommand(_ => ChangePassword(), _ => SelectedAdmin != null);

            LoadAdmins();
        }

        public ObservableCollection<Admin> Admins { get; }

        // Role options
        public string[] RoleOptions => AdminRoles.AllRoles;

        // Access control
        public bool CanManageAdmins => _authService.IsAdmin;
        public bool CanDeleteAdmin => _authService.IsAdmin && 
                                       SelectedAdmin != null && 
                                       SelectedAdmin.Id != _authService.CurrentUser?.Id;

        public Admin? SelectedAdmin
        {
            get => _selectedAdmin;
            set
            {
                SetProperty(ref _selectedAdmin, value);
                OnPropertyChanged(nameof(CanDeleteAdmin));
            }
        }

        public bool IsEditing
        {
            get => _isEditing;
            set => SetProperty(ref _isEditing, value);
        }

        public Admin EditingAdmin
        {
            get => _editingAdmin;
            set => SetProperty(ref _editingAdmin, value);
        }

        public string NewPassword
        {
            get => _newPassword;
            set => SetProperty(ref _newPassword, value);
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool IsNewAdmin => EditingAdmin.Id == 0;

        // Commands
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ChangePasswordCommand { get; }

        private void LoadAdmins()
        {
            Admins.Clear();
            foreach (var admin in _adminService.GetAll())
            {
                Admins.Add(admin);
            }
        }

        private void StartAdd()
        {
            ErrorMessage = string.Empty;
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;
            EditingAdmin = new Admin
            {
                Role = AdminRoles.Staff,
                IsActive = true
            };
            IsEditing = true;
            OnPropertyChanged(nameof(IsNewAdmin));
        }

        private void StartEdit()
        {
            if (SelectedAdmin == null) return;

            ErrorMessage = string.Empty;
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;
            EditingAdmin = new Admin
            {
                Id = SelectedAdmin.Id,
                Username = SelectedAdmin.Username,
                FullName = SelectedAdmin.FullName,
                Role = SelectedAdmin.Role,
                IsActive = SelectedAdmin.IsActive
            };
            IsEditing = true;
            OnPropertyChanged(nameof(IsNewAdmin));
        }

        private void DeleteAdmin()
        {
            if (SelectedAdmin == null) return;
            if (SelectedAdmin.Id == _authService.CurrentUser?.Id) return;

            _adminService.Delete(SelectedAdmin.Id);
            LoadAdmins();
        }

        private void Save()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(EditingAdmin.Username))
            {
                ErrorMessage = "Username is required";
                return;
            }

            // Check for duplicate username
            var existing = _adminService.GetByUsername(EditingAdmin.Username);
            if (existing != null && existing.Id != EditingAdmin.Id)
            {
                ErrorMessage = "Username already exists";
                return;
            }

            if (EditingAdmin.Id == 0)
            {
                // New admin - require password
                if (string.IsNullOrWhiteSpace(NewPassword))
                {
                    ErrorMessage = "Password is required for new admin";
                    return;
                }

                if (NewPassword != ConfirmPassword)
                {
                    ErrorMessage = "Passwords do not match";
                    return;
                }

                if (NewPassword.Length < 6)
                {
                    ErrorMessage = "Password must be at least 6 characters";
                    return;
                }

                _adminService.Add(EditingAdmin, NewPassword);
            }
            else
            {
                _adminService.Update(EditingAdmin);
                
                // Update password if provided
                if (!string.IsNullOrWhiteSpace(NewPassword))
                {
                    if (NewPassword != ConfirmPassword)
                    {
                        ErrorMessage = "Passwords do not match";
                        return;
                    }

                    if (NewPassword.Length < 6)
                    {
                        ErrorMessage = "Password must be at least 6 characters";
                        return;
                    }

                    _adminService.UpdatePassword(EditingAdmin.Id, NewPassword);
                }
            }

            IsEditing = false;
            LoadAdmins();
        }

        private void CancelEdit()
        {
            IsEditing = false;
            EditingAdmin = new Admin();
            ErrorMessage = string.Empty;
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;
        }

        private void ChangePassword()
        {
            if (SelectedAdmin == null) return;
            if (string.IsNullOrWhiteSpace(NewPassword)) return;
            if (NewPassword != ConfirmPassword) return;
            if (NewPassword.Length < 6) return;

            _adminService.UpdatePassword(SelectedAdmin.Id, NewPassword);
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;
        }
    }
}
