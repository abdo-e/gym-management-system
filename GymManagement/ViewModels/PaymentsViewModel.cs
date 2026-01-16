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
    /// ViewModel for payment management with recording and renewal.
    /// </summary>
    public class PaymentsViewModel : BaseViewModel
    {
        private readonly IPaymentService _paymentService;
        private readonly IMemberService _memberService;
        private readonly IMembershipPlanService _planService;

        private DateTime _startDate;
        private DateTime _endDate;
        private Payment? _selectedPayment;
        private Member? _selectedMember;
        private bool _isRecordingPayment;
        private decimal _newPaymentAmount;
        private string _newPaymentMethod = "Cash";
        private int? _renewalPlanId;

        public PaymentsViewModel(
            IPaymentService paymentService,
            IMemberService memberService,
            IMembershipPlanService planService)
        {
            _paymentService = paymentService;
            _memberService = memberService;
            _planService = planService;

            Payments = new ObservableCollection<Payment>();
            Members = new ObservableCollection<Member>();
            MembershipPlans = new ObservableCollection<MembershipPlan>();
            MemberPaymentHistory = new ObservableCollection<Payment>();
            UnpaidMembers = new ObservableCollection<Member>();

            _startDate = DateTime.Today.AddMonths(-1);
            _endDate = DateTime.Today;

            // Commands
            SearchCommand = new RelayCommand(_ => LoadPayments());
            ShowMemberHistoryCommand = new RelayCommand<Member>(ShowMemberHistory);
            StartRecordPaymentCommand = new RelayCommand(_ => StartRecordPayment(), _ => SelectedMember != null);
            RecordPaymentCommand = new RelayCommand(_ => RecordPayment());
            CancelRecordCommand = new RelayCommand(_ => CancelRecord());
            DeleteCommand = new RelayCommand(_ => DeletePayment(), _ => SelectedPayment != null);

            LoadData();
        }

        // Collections
        public ObservableCollection<Payment> Payments { get; }
        public ObservableCollection<Member> Members { get; }
        public ObservableCollection<MembershipPlan> MembershipPlans { get; }
        public ObservableCollection<Payment> MemberPaymentHistory { get; }
        public ObservableCollection<Member> UnpaidMembers { get; }

        // Payment methods
        public string[] PaymentMethods => new[] { "Cash", "Credit Card", "Debit Card", "Bank Transfer", "Check" };

        // Properties
        public DateTime StartDate
        {
            get => _startDate;
            set
            {
                if (SetProperty(ref _startDate, value))
                    LoadPayments();
            }
        }

        public DateTime EndDate
        {
            get => _endDate;
            set
            {
                if (SetProperty(ref _endDate, value))
                    LoadPayments();
            }
        }

        public Payment? SelectedPayment
        {
            get => _selectedPayment;
            set => SetProperty(ref _selectedPayment, value);
        }

        public Member? SelectedMember
        {
            get => _selectedMember;
            set
            {
                if (SetProperty(ref _selectedMember, value) && value != null)
                {
                    LoadMemberHistory();
                    // Set default payment amount based on plan
                    if (value.MembershipPlan != null)
                    {
                        NewPaymentAmount = value.MembershipPlan.Price;
                    }
                }
            }
        }

        public bool IsRecordingPayment
        {
            get => _isRecordingPayment;
            set => SetProperty(ref _isRecordingPayment, value);
        }

        public decimal NewPaymentAmount
        {
            get => _newPaymentAmount;
            set => SetProperty(ref _newPaymentAmount, value);
        }

        public string NewPaymentMethod
        {
            get => _newPaymentMethod;
            set => SetProperty(ref _newPaymentMethod, value);
        }

        public int? RenewalPlanId
        {
            get => _renewalPlanId;
            set => SetProperty(ref _renewalPlanId, value);
        }

        // Commands
        public ICommand SearchCommand { get; }
        public ICommand ShowMemberHistoryCommand { get; }
        public ICommand StartRecordPaymentCommand { get; }
        public ICommand RecordPaymentCommand { get; }
        public ICommand CancelRecordCommand { get; }
        public ICommand DeleteCommand { get; }

        private void LoadData()
        {
            LoadPayments();
            LoadMembers();
            LoadMembershipPlans();
            LoadUnpaidMembers();
        }

        private void LoadPayments()
        {
            var payments = _paymentService.GetByDateRange(StartDate, EndDate);
            Payments.Clear();
            foreach (var payment in payments)
            {
                Payments.Add(payment);
            }
        }

        private void LoadMembers()
        {
            Members.Clear();
            foreach (var member in _memberService.GetAll())
            {
                Members.Add(member);
            }
        }

        private void LoadMembershipPlans()
        {
            MembershipPlans.Clear();
            foreach (var plan in _planService.GetActive())
            {
                MembershipPlans.Add(plan);
            }
        }

        private void LoadUnpaidMembers()
        {
            var unpaid = _memberService.Search("", "Pending", null, null)
                .Concat(_memberService.Search("", "Expired", null, null))
                .Concat(_memberService.GetExpiredMembers());

            UnpaidMembers.Clear();
            foreach (var member in unpaid.DistinctBy(m => m.Id).Take(20))
            {
                UnpaidMembers.Add(member);
            }
        }

        private void LoadMemberHistory()
        {
            MemberPaymentHistory.Clear();
            if (SelectedMember == null) return;

            foreach (var payment in _paymentService.GetByMember(SelectedMember.Id))
            {
                MemberPaymentHistory.Add(payment);
            }
        }

        private void ShowMemberHistory(Member? member)
        {
            if (member != null)
            {
                SelectedMember = member;
            }
        }

        private void StartRecordPayment()
        {
            if (SelectedMember == null) return;
            
            NewPaymentMethod = "Cash";
            if (SelectedMember.MembershipPlan != null)
            {
                NewPaymentAmount = SelectedMember.MembershipPlan.Price;
                RenewalPlanId = SelectedMember.MembershipPlanId;
            }
            IsRecordingPayment = true;
        }

        private void RecordPayment()
        {
            if (SelectedMember == null) return;
            if (NewPaymentAmount <= 0) return;

            _paymentService.RecordPaymentAndRenew(
                SelectedMember.Id,
                NewPaymentAmount,
                NewPaymentMethod,
                RenewalPlanId
            );

            IsRecordingPayment = false;
            LoadPayments();
            LoadMemberHistory();
            LoadUnpaidMembers();
            
            // Refresh member data
            SelectedMember = _memberService.GetById(SelectedMember.Id);
        }

        private void CancelRecord()
        {
            IsRecordingPayment = false;
        }

        private void DeletePayment()
        {
            if (SelectedPayment == null) return;

            _paymentService.Delete(SelectedPayment.Id);
            LoadPayments();
            if (SelectedMember != null)
            {
                LoadMemberHistory();
            }
        }
    }
}
