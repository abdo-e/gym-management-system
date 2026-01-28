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
    public class ProgressTrackingViewModel : BaseViewModel
    {
        private readonly IMeasurementService _measurementService;
        private readonly IMemberService _memberService;

        private Member? _selectedMember;
        private MemberMeasurement? _selectedMeasurement;
        private bool _isEditing;
        private MemberMeasurement _editingMeasurement = new();

        public ProgressTrackingViewModel(IMeasurementService measurementService, IMemberService memberService)
        {
            _measurementService = measurementService;
            _memberService = memberService;

            Members = new ObservableCollection<Member>();
            Measurements = new ObservableCollection<MemberMeasurement>();

            // Commands
            AddCommand = new RelayCommand(_ => StartAdd(), _ => SelectedMember != null);
            EditCommand = new RelayCommand(_ => StartEdit(), _ => SelectedMeasurement != null);
            DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedMeasurement != null);
            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => CancelEdit());

            LoadMembers();
        }

        // Collections
        public ObservableCollection<Member> Members { get; }
        public ObservableCollection<MemberMeasurement> Measurements { get; }

        // Charts
        public ISeries[] WeightSeries { get; private set; } = Array.Empty<ISeries>();
        public ISeries[] BodyFatSeries { get; private set; } = Array.Empty<ISeries>();
        public Axis[] XAxes { get; private set; } = Array.Empty<Axis>();

        // Properties
        public Member? SelectedMember
        {
            get => _selectedMember;
            set
            {
                if (SetProperty(ref _selectedMember, value))
                {
                    LoadMeasurements();
                }
            }
        }

        public MemberMeasurement? SelectedMeasurement
        {
            get => _selectedMeasurement;
            set => SetProperty(ref _selectedMeasurement, value);
        }

        public bool IsEditing
        {
            get => _isEditing;
            set => SetProperty(ref _isEditing, value);
        }

        public MemberMeasurement EditingMeasurement
        {
            get => _editingMeasurement;
            set => SetProperty(ref _editingMeasurement, value);
        }

        // Commands
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        private void LoadMembers()
        {
            var members = _memberService.GetAll();
            Members.Clear();
            foreach (var m in members)
            {
                Members.Add(m);
            }
            if (Members.Any())
            {
                SelectedMember = Members.First();
            }
        }

        private void LoadMeasurements()
        {
            if (SelectedMember == null)
            {
                Measurements.Clear();
                WeightSeries = Array.Empty<ISeries>();
                BodyFatSeries = Array.Empty<ISeries>();
                return;
            }

            var measurements = _measurementService.GetForMember(SelectedMember.Id).ToList();
            Measurements.Clear();
            foreach (var m in measurements)
            {
                Measurements.Add(m);
            }

            UpdateCharts();
        }

        private void UpdateCharts()
        {
            if (SelectedMember == null || !Measurements.Any())
            {
                WeightSeries = Array.Empty<ISeries>();
                BodyFatSeries = Array.Empty<ISeries>();
                OnPropertyChanged(nameof(WeightSeries));
                OnPropertyChanged(nameof(BodyFatSeries));
                return;
            }

            var recent = _measurementService.GetLatestMeasurements(SelectedMember.Id, 10).ToList();
            
            WeightSeries = new ISeries[]
            {
                new LineSeries<double?>
                {
                    Values = recent.Select(m => m.Weight).ToArray(),
                    Name = "Weight (kg)",
                    Stroke = new SolidColorPaint(SKColors.Blue) { StrokeThickness = 3 },
                    Fill = null,
                    GeometrySize = 10
                }
            };

            BodyFatSeries = new ISeries[]
            {
                new LineSeries<double?>
                {
                    Values = recent.Select(m => m.BodyFatPercentage).ToArray(),
                    Name = "Body Fat (%)",
                    Stroke = new SolidColorPaint(SKColors.OrangeRed) { StrokeThickness = 3 },
                    Fill = null,
                    GeometrySize = 10
                }
            };

            XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = recent.Select(m => m.Date.ToString("MMM dd")).ToArray(),
                    LabelsPaint = new SolidColorPaint(SKColors.Gray)
                }
            };

            OnPropertyChanged(nameof(WeightSeries));
            OnPropertyChanged(nameof(BodyFatSeries));
            OnPropertyChanged(nameof(XAxes));
        }

        private void StartAdd()
        {
            if (SelectedMember == null) return;
            EditingMeasurement = new MemberMeasurement
            {
                MemberId = SelectedMember.Id,
                Date = DateTime.Today
            };
            IsEditing = true;
        }

        private void StartEdit()
        {
            if (SelectedMeasurement == null) return;
            EditingMeasurement = new MemberMeasurement
            {
                Id = SelectedMeasurement.Id,
                MemberId = SelectedMeasurement.MemberId,
                Date = SelectedMeasurement.Date,
                Weight = SelectedMeasurement.Weight,
                BodyFatPercentage = SelectedMeasurement.BodyFatPercentage,
                Chest = SelectedMeasurement.Chest,
                Waist = SelectedMeasurement.Waist,
                Hips = SelectedMeasurement.Hips,
                LeftArm = SelectedMeasurement.LeftArm,
                RightArm = SelectedMeasurement.RightArm,
                LeftThigh = SelectedMeasurement.LeftThigh,
                RightThigh = SelectedMeasurement.RightThigh,
                Notes = SelectedMeasurement.Notes
            };
            IsEditing = true;
        }

        private void Delete()
        {
            if (SelectedMeasurement == null) return;
            _measurementService.Delete(SelectedMeasurement.Id);
            LoadMeasurements();
        }

        private void Save()
        {
            if (EditingMeasurement.Id == 0)
                _measurementService.Add(EditingMeasurement);
            else
                _measurementService.Update(EditingMeasurement);

            IsEditing = false;
            LoadMeasurements();
        }

        private void CancelEdit()
        {
            IsEditing = false;
        }
    }
}
