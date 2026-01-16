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
    /// ViewModel for attendance tracking with check-in/out and filtering.
    /// </summary>
    public class AttendanceViewModel : BaseViewModel
    {
        private readonly IAttendanceService _attendanceService;
        private readonly IMemberService _memberService;

        private string _memberIdInput = string.Empty;
        private Member? _selectedMember;
        private DateTime _filterStartDate;
        private DateTime _filterEndDate;
        private string _filterOption = "Today";
        private Attendance? _selectedAttendance;

        public AttendanceViewModel(IAttendanceService attendanceService, IMemberService memberService)
        {
            _attendanceService = attendanceService;
            _memberService = memberService;

            TodayAttendance = new ObservableCollection<Attendance>();
            FilteredAttendance = new ObservableCollection<Attendance>();
            ActiveMembers = new ObservableCollection<Member>();
            MemberAttendance = new ObservableCollection<Attendance>();

            _filterStartDate = DateTime.Today.AddDays(-7);
            _filterEndDate = DateTime.Today;

            // Commands
            CheckInCommand = new RelayCommand(_ => CheckInMember());
            CheckInByIdCommand = new RelayCommand(_ => CheckInById());
            CheckOutCommand = new RelayCommand(_ => CheckOut(), _ => SelectedAttendance != null && SelectedAttendance.CheckOutTime == null);
            FilterCommand = new RelayCommand(_ => ApplyFilter());
            ShowMemberAttendanceCommand = new RelayCommand<Member>(ShowMemberAttendance);
            DeleteCommand = new RelayCommand(_ => DeleteAttendance(), _ => SelectedAttendance != null);

            LoadData();
        }

        // Collections
        public ObservableCollection<Attendance> TodayAttendance { get; }
        public ObservableCollection<Attendance> FilteredAttendance { get; }
        public ObservableCollection<Member> ActiveMembers { get; }
        public ObservableCollection<Attendance> MemberAttendance { get; }

        // Filter options
        public string[] FilterOptions => new[] { "Today", "Last 7 Days", "Last 30 Days", "Custom Range" };

        // Properties
        public string MemberIdInput
        {
            get => _memberIdInput;
            set => SetProperty(ref _memberIdInput, value);
        }

        public Member? SelectedMember
        {
            get => _selectedMember;
            set
            {
                if (SetProperty(ref _selectedMember, value) && value != null)
                {
                    LoadMemberAttendance();
                }
            }
        }

        public DateTime FilterStartDate
        {
            get => _filterStartDate;
            set => SetProperty(ref _filterStartDate, value);
        }

        public DateTime FilterEndDate
        {
            get => _filterEndDate;
            set => SetProperty(ref _filterEndDate, value);
        }

        public string FilterOption
        {
            get => _filterOption;
            set
            {
                if (SetProperty(ref _filterOption, value))
                {
                    UpdateFilterDates();
                    ApplyFilter();
                }
            }
        }

        public Attendance? SelectedAttendance
        {
            get => _selectedAttendance;
            set => SetProperty(ref _selectedAttendance, value);
        }

        public bool IsCustomRange => FilterOption == "Custom Range";

        // Commands
        public ICommand CheckInCommand { get; }
        public ICommand CheckInByIdCommand { get; }
        public ICommand CheckOutCommand { get; }
        public ICommand FilterCommand { get; }
        public ICommand ShowMemberAttendanceCommand { get; }
        public ICommand DeleteCommand { get; }

        private void LoadData()
        {
            LoadTodayAttendance();
            LoadActiveMembers();
            ApplyFilter();
        }

        private void LoadTodayAttendance()
        {
            var today = _attendanceService.GetByDate(DateTime.Today);
            TodayAttendance.Clear();
            foreach (var attendance in today)
            {
                TodayAttendance.Add(attendance);
            }
        }

        private void LoadActiveMembers()
        {
            ActiveMembers.Clear();
            foreach (var member in _memberService.GetAll().Where(m => m.IsMembershipActive))
            {
                ActiveMembers.Add(member);
            }
        }

        private void UpdateFilterDates()
        {
            switch (FilterOption)
            {
                case "Today":
                    FilterStartDate = DateTime.Today;
                    FilterEndDate = DateTime.Today;
                    break;
                case "Last 7 Days":
                    FilterStartDate = DateTime.Today.AddDays(-7);
                    FilterEndDate = DateTime.Today;
                    break;
                case "Last 30 Days":
                    FilterStartDate = DateTime.Today.AddDays(-30);
                    FilterEndDate = DateTime.Today;
                    break;
            }
            OnPropertyChanged(nameof(IsCustomRange));
        }

        private void ApplyFilter()
        {
            var filtered = _attendanceService.GetByDateRange(FilterStartDate, FilterEndDate);
            FilteredAttendance.Clear();
            foreach (var attendance in filtered)
            {
                FilteredAttendance.Add(attendance);
            }
        }

        private void CheckInMember()
        {
            if (SelectedMember == null) return;

            _attendanceService.CheckIn(SelectedMember.Id);
            LoadTodayAttendance();
            ApplyFilter();
            if (MemberAttendance.Any())
            {
                LoadMemberAttendance();
            }
        }

        private void CheckInById()
        {
            if (string.IsNullOrWhiteSpace(MemberIdInput)) return;

            // Try to parse as ID first
            if (int.TryParse(MemberIdInput, out int memberId))
            {
                var member = _memberService.GetById(memberId);
                if (member != null && member.IsMembershipActive)
                {
                    _attendanceService.CheckIn(memberId);
                    MemberIdInput = string.Empty;
                    LoadTodayAttendance();
                    ApplyFilter();
                    return;
                }
            }

            // Try to find by phone
            var byPhone = _memberService.GetByPhone(MemberIdInput);
            if (byPhone != null && byPhone.IsMembershipActive)
            {
                _attendanceService.CheckIn(byPhone.Id);
                MemberIdInput = string.Empty;
                LoadTodayAttendance();
                ApplyFilter();
            }
        }

        private void CheckOut()
        {
            if (SelectedAttendance == null) return;

            _attendanceService.CheckOut(SelectedAttendance.Id);
            LoadTodayAttendance();
            ApplyFilter();
        }

        private void LoadMemberAttendance()
        {
            MemberAttendance.Clear();
            if (SelectedMember == null) return;

            foreach (var attendance in _attendanceService.GetLast30Days(SelectedMember.Id))
            {
                MemberAttendance.Add(attendance);
            }
        }

        private void ShowMemberAttendance(Member? member)
        {
            if (member != null)
            {
                SelectedMember = member;
            }
        }

        private void DeleteAttendance()
        {
            if (SelectedAttendance == null) return;

            _attendanceService.Delete(SelectedAttendance.Id);
            LoadTodayAttendance();
            ApplyFilter();
        }
    }
}
