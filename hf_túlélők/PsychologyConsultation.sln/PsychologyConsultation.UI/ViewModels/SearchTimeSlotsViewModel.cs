using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using PsychologyConsultation.Core.Data;
using PsychologyConsultation.Core.Models;
using PsychologyConsultation.UI.Commands;

namespace PsychologyConsultation.UI.ViewModels
{
    public class SearchTimeSlotsViewModel : ViewModelBase
    {

        public DateTimeOffset MinDate { get; } = DateTimeOffset.Now.Date;
        private readonly ApplicationContext _context;

        private Specialization? _selectedSpecialization;
        private Psychologist? _selectedPsychologist;
        private DateTimeOffset? _selectedDate = DateTimeOffset.Now.Date;
        private TimeSlot? _selectedTimeSlot;
        private string _message = string.Empty;

        public ObservableCollection<Specialization>
            Specializations
        { get; } = new();

        public ObservableCollection<Psychologist>
            Psychologists
        { get; } = new();

        public ObservableCollection<TimeSlot>
            TimeSlots
        { get; } = new();

        public ICommand SearchCommand { get; }
        public ICommand BookCommand { get; }
        public ICommand ClearFiltersCommand { get; }

        public Specialization? SelectedSpecialization
        {
            get => _selectedSpecialization;
            set => SetProperty(ref _selectedSpecialization, value);
        }

        public Psychologist? SelectedPsychologist
        {
            get => _selectedPsychologist;
            set => SetProperty(ref _selectedPsychologist, value);
        }

        public DateTimeOffset? SelectedDate
        {
            get => _selectedDate;
            set => SetProperty(ref _selectedDate, value);
        }

        public TimeSlot? SelectedTimeSlot
        {
            get => _selectedTimeSlot;
            set
            {
                if (SetProperty(ref _selectedTimeSlot, value))
                {
                    (BookCommand as RelayCommand)?
                        .RaiseCanExecuteChanged();
                }
            }
        }

        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        public SearchTimeSlotsViewModel(
            ApplicationContext context)
        {
            _context = context;

            SearchCommand = new RelayCommand(
                _ => Search());

            BookCommand = new RelayCommand(
                _ => Book(),
                _ => SelectedTimeSlot != null);

            ClearFiltersCommand = new RelayCommand(
                _ => ClearFilters());

            LoadFilters();
            Search();
        }

        private void LoadFilters()
        {
            foreach (var item in
                _context.Repositories.Specializations.GetAll())
            {
                if (item.Active)
                    Specializations.Add(item);
            }

            foreach (var item in
                _context.Repositories.Psychologists.GetAll())
            {
                if (item.Active)
                    Psychologists.Add(item);
            }
        }

        private void Search()
        {
            try
            {
                Message = string.Empty;
                SelectedTimeSlot = null;

                DateOnly? date = SelectedDate.HasValue
                    ? DateOnly.FromDateTime(
                        SelectedDate.Value.DateTime)
                    : null;

                var results = _context.TimeSlots.SearchAvailable(
                    SelectedSpecialization?.IdentificationNumber,
                    SelectedPsychologist?.IdentificationNumber,
                    date);

                TimeSlots.Clear();

                foreach (var slot in results)
                {
                    TimeSlots.Add(slot);
                }

                Message = $"{TimeSlots.Count} elérhető időpont.";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }

        private void Book()
        {
            if (SelectedTimeSlot == null)
                return;

            try
            {
                _context.Bookings.Book(
                    SelectedTimeSlot.IdentificationNumber);

                Search();

                Message = "Sikeres időpontfoglalás!";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }

        private void ClearFilters()
        {
            SelectedSpecialization = null;
            SelectedPsychologist = null;
            SelectedDate = DateTimeOffset.Now.Date;

            Search();
        }
    }
}