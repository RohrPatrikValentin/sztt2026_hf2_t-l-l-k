using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using PsychologyConsultation.Core.Data;
using PsychologyConsultation.Core.Models.Statistics;
using PsychologyConsultation.UI.Commands;

namespace PsychologyConsultation.UI.ViewModels
{
    public class PsychologistUtilizationRow
    {
        public PsychologistUtilization Data { get; }

        public string PsychologistName =>
            Data.PsychologistName;

        public long TotalMinutes =>
            Data.TotalMinutes;

        public long BookedMinutes =>
            Data.BookedMinutes;

        public double ProgressValue =>
            Data.UtilizationPercentage ?? 0;

        public string UtilizationText =>
            Data.UtilizationPercentage.HasValue
                ? $"{Data.UtilizationPercentage.Value:F2}%"
                : "Nem értelmezhető";

        public PsychologistUtilizationRow(
            PsychologistUtilization data)
        {
            Data = data;
        }
    }

    public class StatisticsViewModel : ViewModelBase
    {
        private readonly ApplicationContext _context;

        public ObservableCollection<PsychologistUtilizationRow>
            Utilization
        { get; } = new();

        public ObservableCollection<SpecializationPopularity>
            Popularity
        { get; } = new();

        private DateTimeOffset? _startDate =
            DateTimeOffset.Now.Date.AddDays(-30);

        private DateTimeOffset? _endDate =
            DateTimeOffset.Now.Date.AddDays(30);

        private string _message = string.Empty;

        public DateTimeOffset? StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }

        public DateTimeOffset? EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }

        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        public ICommand CalculateCommand { get; }

        public StatisticsViewModel(ApplicationContext context)
        {
            _context = context;

            CalculateCommand =
                new RelayCommand(_ => Calculate());

            Calculate();
        }

        private void Calculate()
        {
            Utilization.Clear();
            Popularity.Clear();

            try
            {
                if (!StartDate.HasValue || !EndDate.HasValue)
                {
                    Message = "Mindkét dátum megadása kötelező.";
                    return;
                }

                DateOnly start = DateOnly.FromDateTime(
                    StartDate.Value.DateTime);

                DateOnly end = DateOnly.FromDateTime(
                    EndDate.Value.DateTime);

                if (start > end)
                {
                    Message = "Érvénytelen dátumintervallum.";
                    return;
                }

                var utilizationResults =
                    _context.Statistics.GetUtilization(start, end);

                var popularityResults =
                    _context.Statistics.GetPopularity(start, end);

                foreach (var item in utilizationResults)
                {
                    Utilization.Add(
                        new PsychologistUtilizationRow(item));
                }

                foreach (var item in popularityResults)
                {
                    Popularity.Add(item);
                }

                Message =
                    $"Statisztika elkészült: " +
                    $"{start:yyyy.MM.dd.} - {end:yyyy.MM.dd.}";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }
    }
}