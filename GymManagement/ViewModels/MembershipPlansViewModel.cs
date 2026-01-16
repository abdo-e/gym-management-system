using System.Collections.ObjectModel;
using System.Windows.Input;
using GymManagement.Helpers;
using GymManagement.Models;
using GymManagement.Services;

namespace GymManagement.ViewModels
{
    /// <summary>
    /// ViewModel for membership plan management with CRUD operations.
    /// </summary>
    public class MembershipPlansViewModel : BaseViewModel
    {
        private readonly IMembershipPlanService _planService;

        private MembershipPlan? _selectedPlan;
        private bool _isEditing;
        private MembershipPlan _editingPlan = new();

        public MembershipPlansViewModel(IMembershipPlanService planService)
        {
            _planService = planService;

            Plans = new ObservableCollection<MembershipPlan>();

            // Commands
            AddCommand = new RelayCommand(_ => StartAdd());
            EditCommand = new RelayCommand(_ => StartEdit(), _ => SelectedPlan != null);
            DeleteCommand = new RelayCommand(_ => DeletePlan(), _ => SelectedPlan != null);
            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => CancelEdit());

            LoadPlans();
        }

        public ObservableCollection<MembershipPlan> Plans { get; }

        public MembershipPlan? SelectedPlan
        {
            get => _selectedPlan;
            set => SetProperty(ref _selectedPlan, value);
        }

        public bool IsEditing
        {
            get => _isEditing;
            set => SetProperty(ref _isEditing, value);
        }

        public MembershipPlan EditingPlan
        {
            get => _editingPlan;
            set => SetProperty(ref _editingPlan, value);
        }

        // Commands
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        private void LoadPlans()
        {
            Plans.Clear();
            foreach (var plan in _planService.GetAll())
            {
                Plans.Add(plan);
            }
        }

        private void StartAdd()
        {
            EditingPlan = new MembershipPlan
            {
                IsActive = true
            };
            IsEditing = true;
        }

        private void StartEdit()
        {
            if (SelectedPlan == null) return;

            EditingPlan = new MembershipPlan
            {
                Id = SelectedPlan.Id,
                Name = SelectedPlan.Name,
                DurationDays = SelectedPlan.DurationDays,
                Price = SelectedPlan.Price,
                Description = SelectedPlan.Description,
                IsActive = SelectedPlan.IsActive
            };
            IsEditing = true;
        }

        private void DeletePlan()
        {
            if (SelectedPlan == null) return;

            _planService.Delete(SelectedPlan.Id);
            LoadPlans();
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(EditingPlan.Name)) return;
            if (EditingPlan.DurationDays <= 0) return;
            if (EditingPlan.Price < 0) return;

            if (EditingPlan.Id == 0)
            {
                _planService.Add(EditingPlan);
            }
            else
            {
                _planService.Update(EditingPlan);
            }

            IsEditing = false;
            LoadPlans();
        }

        private void CancelEdit()
        {
            IsEditing = false;
            EditingPlan = new MembershipPlan();
        }
    }
}
