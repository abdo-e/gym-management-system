using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using GymManagement.Helpers;
using GymManagement.Models;
using GymManagement.Services;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace GymManagement.ViewModels
{
    /// <summary>
    /// ViewModel for the dashboard with statistics and charts.
    /// </summary>
    public class DashboardViewModel : BaseViewModel
    {
        private readonly IMemberService _memberService;
        private readonly IAttendanceService _attendanceService;
        private readonly IPaymentService _paymentService;

        private int _activeMemberCount;
        private int _todayCheckInsCount;
        private decimal _monthlyRevenue;
        private int _expiringMembersCount;

        public DashboardViewModel(
            IMemberService memberService,
            IAttendanceService attendanceService,
            IPaymentService paymentService)
        {
            _memberService = memberService;
            _attendanceService = attendanceService;
            _paymentService = paymentService;

            ExpiringMembers = new ObservableCollection<Member>();
            RecentCheckIns = new ObservableCollection<Attendance>();

            RefreshCommand = new RelayCommand(_ => LoadData());

            LoadData();
            InitializeCharts();
        }

        // Statistics
        public int ActiveMemberCount
        {
            get => _activeMemberCount;
            set => SetProperty(ref _activeMemberCount, value);
        }

        public int TodayCheckInsCount
        {
            get => _todayCheckInsCount;
            set => SetProperty(ref _todayCheckInsCount, value);
        }

        public decimal MonthlyRevenue
        {
            get => _monthlyRevenue;
            set => SetProperty(ref _monthlyRevenue, value);
        }

        public int ExpiringMembersCount
        {
            get => _expiringMembersCount;
            set => SetProperty(ref _expiringMembersCount, value);
        }

        // Collections
        public ObservableCollection<Member> ExpiringMembers { get; }
        public ObservableCollection<Attendance> RecentCheckIns { get; }

        // Charts
        public ISeries[] MembershipSeries { get; private set; } = Array.Empty<ISeries>();
        public ISeries[] RevenueSeries { get; private set; } = Array.Empty<ISeries>();
        public Axis[] XAxes { get; private set; } = Array.Empty<Axis>();
        public Axis[] RevenueXAxes { get; private set; } = Array.Empty<Axis>();

        public ICommand RefreshCommand { get; }

        private void LoadData()
        {
            // Load statistics
            ActiveMemberCount = _memberService.GetActiveMemberCount();
            TodayCheckInsCount = _attendanceService.GetTodayCheckInCount();
            MonthlyRevenue = _paymentService.GetMonthlyRevenue(DateTime.Now.Year, DateTime.Now.Month);

            // Load expiring members
            var expiring = _memberService.GetExpiringMembers(7).ToList();
            ExpiringMembersCount = expiring.Count;
            
            ExpiringMembers.Clear();
            foreach (var member in expiring.Take(5))
            {
                ExpiringMembers.Add(member);
            }

            // Load recent check-ins
            var recentCheckIns = _attendanceService.GetByDate(DateTime.Today).Take(10).ToList();
            RecentCheckIns.Clear();
            foreach (var checkIn in recentCheckIns)
            {
                RecentCheckIns.Add(checkIn);
            }
        }

        private void InitializeCharts()
        {
            // Monthly check-ins chart (last 7 days)
            var last7Days = Enumerable.Range(0, 7)
                .Select(i => DateTime.Today.AddDays(-6 + i))
                .ToList();

            var checkInCounts = last7Days
                .Select(date => (double)_attendanceService.GetByDate(date).Count())
                .ToArray();

            MembershipSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Values = checkInCounts,
                    Name = "Daily Check-ins",
                    Stroke = new SolidColorPaint(new SKColor(33, 150, 243)) { StrokeThickness = 3 },
                    Fill = new SolidColorPaint(new SKColor(33, 150, 243, 50)),
                    GeometryFill = new SolidColorPaint(new SKColor(33, 150, 243)),
                    GeometryStroke = new SolidColorPaint(new SKColor(255, 255, 255)) { StrokeThickness = 2 },
                    GeometrySize = 8
                }
            };

            XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = last7Days.Select(d => d.ToString("ddd")).ToArray(),
                    LabelsPaint = new SolidColorPaint(new SKColor(150, 150, 150))
                }
            };

            // Monthly revenue chart (last 6 months)
            var last6Months = Enumerable.Range(0, 6)
                .Select(i => DateTime.Today.AddMonths(-5 + i))
                .ToList();

            var revenueValues = last6Months
                .Select(date => (double)_paymentService.GetMonthlyRevenue(date.Year, date.Month))
                .ToArray();

            RevenueSeries = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Values = revenueValues,
                    Name = "Monthly Revenue",
                    Fill = new SolidColorPaint(new SKColor(76, 175, 80)),
                    MaxBarWidth = 40
                }
            };

            RevenueXAxes = new Axis[]
            {
                new Axis
                {
                    Labels = last6Months.Select(d => d.ToString("MMM")).ToArray(),
                    LabelsPaint = new SolidColorPaint(new SKColor(150, 150, 150))
                }
            };

            OnPropertyChanged(nameof(MembershipSeries));
            OnPropertyChanged(nameof(RevenueSeries));
            OnPropertyChanged(nameof(XAxes));
            OnPropertyChanged(nameof(RevenueXAxes));
        }
    }
}
