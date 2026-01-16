using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using GymManagement.Helpers;
using GymManagement.Models;
using GymManagement.Services;

namespace GymManagement.ViewModels
{
    /// <summary>
    /// ViewModel for member management with CRUD, search, and filtering.
    /// </summary>
    public class MembersViewModel : BaseViewModel
    {
        private readonly IMemberService _memberService;
        private readonly IMembershipPlanService _planService;

        private string _searchText = string.Empty;
        private string _statusFilter = "All";
        private int _planFilter;
        private string _genderFilter = "All";
        private Member? _selectedMember;
        private bool _isEditing;
        private Member _editingMember = new();

        public MembersViewModel(IMemberService memberService, IMembershipPlanService planService)
        {
            _memberService = memberService;
            _planService = planService;

            Members = new ObservableCollection<Member>();
            MembershipPlans = new ObservableCollection<MembershipPlan>();

            // Commands
            SearchCommand = new RelayCommand(_ => LoadMembers());
            ClearFiltersCommand = new RelayCommand(_ => ClearFilters());
            AddCommand = new RelayCommand(_ => StartAdd());
            EditCommand = new RelayCommand(_ => StartEdit(), _ => SelectedMember != null);
            DeleteCommand = new RelayCommand(_ => DeleteMember(), _ => SelectedMember != null);
            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => CancelEdit());

            LoadMembershipPlans();
            LoadMembers();
        }

        // Collections
        public ObservableCollection<Member> Members { get; }
        public ObservableCollection<MembershipPlan> MembershipPlans { get; }

        // Filter options
        public string[] StatusOptions => new[] { "All", "Paid", "Pending", "Expired" };
        public string[] GenderOptions => new[] { "All", "Male", "Female", "Other" };

        // Properties
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    LoadMembers();
            }
        }

        public string StatusFilter
        {
            get => _statusFilter;
            set
            {
                if (SetProperty(ref _statusFilter, value))
                    LoadMembers();
            }
        }

        public int PlanFilter
        {
            get => _planFilter;
            set
            {
                if (SetProperty(ref _planFilter, value))
                    LoadMembers();
            }
        }

        public string GenderFilter
        {
            get => _genderFilter;
            set
            {
                if (SetProperty(ref _genderFilter, value))
                    LoadMembers();
            }
        }

        public Member? SelectedMember
        {
            get => _selectedMember;
            set => SetProperty(ref _selectedMember, value);
        }

        public bool IsEditing
        {
            get => _isEditing;
            set => SetProperty(ref _isEditing, value);
        }

        public Member EditingMember
        {
            get => _editingMember;
            set => SetProperty(ref _editingMember, value);
        }

        // Commands
        public ICommand SearchCommand { get; }
        public ICommand ClearFiltersCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        private void LoadMembershipPlans()
        {
            MembershipPlans.Clear();
            MembershipPlans.Add(new MembershipPlan { Id = 0, Name = "All Plans" });
            foreach (var plan in _planService.GetActive())
            {
                MembershipPlans.Add(plan);
            }
        }

        private void LoadMembers()
        {
            var members = _memberService.Search(
                SearchText,
                StatusFilter != "All" ? StatusFilter : null,
                PlanFilter > 0 ? PlanFilter : null,
                GenderFilter != "All" ? GenderFilter : null
            );

            Members.Clear();
            foreach (var member in members)
            {
                Members.Add(member);
            }
        }

        private void ClearFilters()
        {
            SearchText = string.Empty;
            StatusFilter = "All";
            PlanFilter = 0;
            GenderFilter = "All";
            LoadMembers();
        }

        private void StartAdd()
        {
            EditingMember = new Member
            {
                StartDate = DateTime.Today,
                PaymentStatus = "Pending"
            };
            IsEditing = true;
        }

        private void StartEdit()
        {
            if (SelectedMember == null) return;

            // Create a copy for editing
            EditingMember = new Member
            {
                Id = SelectedMember.Id,
                FullName = SelectedMember.FullName,
                Age = SelectedMember.Age,
                Gender = SelectedMember.Gender,
                Phone = SelectedMember.Phone,
                Email = SelectedMember.Email,
                MembershipPlanId = SelectedMember.MembershipPlanId,
                StartDate = SelectedMember.StartDate,
                EndDate = SelectedMember.EndDate,
                PaymentStatus = SelectedMember.PaymentStatus,
                Notes = SelectedMember.Notes
            };
            IsEditing = true;
        }

        private void DeleteMember()
        {
            if (SelectedMember == null) return;

            _memberService.Delete(SelectedMember.Id);
            LoadMembers();
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(EditingMember.FullName)) return;

            // Auto-calculate end date based on plan
            if (EditingMember.MembershipPlanId.HasValue && EditingMember.StartDate.HasValue)
            {
                var plan = _planService.GetById(EditingMember.MembershipPlanId.Value);
                if (plan != null)
                {
                    EditingMember.EndDate = plan.CalculateEndDate(EditingMember.StartDate.Value);
                }
            }

            if (EditingMember.Id == 0)
            {
                _memberService.Add(EditingMember);
            }
            else
            {
                _memberService.Update(EditingMember);
            }

            IsEditing = false;
            LoadMembers();
        }

        private void CancelEdit()
        {
            IsEditing = false;
            EditingMember = new Member();
        }

        /// <summary>
        /// Called when membership plan changes to auto-suggest end date.
        /// </summary>
        public void OnPlanChanged()
        {
            if (EditingMember.MembershipPlanId.HasValue && EditingMember.StartDate.HasValue)
            {
                var plan = _planService.GetById(EditingMember.MembershipPlanId.Value);
                if (plan != null)
                {
                    EditingMember.EndDate = plan.CalculateEndDate(EditingMember.StartDate.Value);
                    OnPropertyChanged(nameof(EditingMember));
                }
            }
        }
    }
}
