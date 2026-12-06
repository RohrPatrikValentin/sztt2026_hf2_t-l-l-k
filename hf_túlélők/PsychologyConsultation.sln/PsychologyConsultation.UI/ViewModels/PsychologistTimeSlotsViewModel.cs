using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using PsychologyConsultation.Core.Data;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Core.Models;
using PsychologyConsultation.UI.Commands;

namespace PsychologyConsultation.UI.ViewModels
{
    public class PsychologistTimeSlotRow
    {
        public TimeSlot Slot { get; }

        public IReadOnlyList<Booking> Bookings { get; }

        public string BookingState
        {
            get
            {
                var booking = Bookings.FirstOrDefault(b =>
                    b.Status != BookingStatus.Cancelled);

                if (booking == null)
                {
                    return "Nincs érvényes foglalás";
                }

                return booking.Status switch
                {
                    BookingStatus.Confirmed => "Foglalt",
                    BookingStatus.Completed => "Teljesített",
                    BookingStatus.NoShow => "Nem jelent meg",
                    _ => booking.Status.ToString()
                };
            }
        }

        public string BookingDetails =>
            Bookings.Count == 0
                ? "Nincs foglalási előzmény."
                : string.Join(
                    Environment.NewLine,
                    Bookings.Select(b =>
                        $"{b.Client.Name} - {b.Status}"));

        public string ActiveText =>
            Slot.Active ? "Aktív" : "Inaktív";

        public string StartTimeText =>
            Slot.StartTime.ToString("yyyy.MM.dd. HH:mm");

        public string ConsultationTypeText =>
            Slot.ConsultationType == Consultation.Personal
                ? "Személyes"
                : "Online";

        public PsychologistTimeSlotRow(
            TimeSlot slot,
            IReadOnlyList<Booking> bookings)
        {
            Slot = slot;
            Bookings = bookings;
        }
    }

    public class PsychologistTimeSlotsViewModel : ViewModelBase
    {
        private readonly ApplicationContext _context;

        public ObservableCollection<PsychologistTimeSlotRow>
            TimeSlots
        { get; } = new();

        public ObservableCollection<Specialization>
            Specializations
        { get; }

        public Consultation[] ConsultationTypes { get; }
            = Enum.GetValues<Consultation>();

        public Specialization? SelectedSpecialization { get; set; }

        public DateTimeOffset? SelectedDate { get; set; }
            = DateTimeOffset.Now.Date.AddDays(1);

        public TimeSpan SelectedTime { get; set; }
            = TimeSpan.FromHours(10);

        public DateTimeOffset MinDate { get; }
            = DateTimeOffset.Now.Date;

        public string DurationMinutes { get; set; } = "50";

        public string Price { get; set; } = "18000";

        public Consultation SelectedConsultationType { get; set; }
            = Consultation.Personal;

        private PsychologistTimeSlotRow? _selectedTimeSlot;

        public PsychologistTimeSlotRow? SelectedTimeSlot
        {
            get => _selectedTimeSlot;
            set => SetProperty(ref _selectedTimeSlot, value);
        }

        private string _message = string.Empty;

        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        public ICommand CreateCommand { get; }

        public ICommand DeactivateCommand { get; }

        public ICommand RefreshCommand { get; }

        public PsychologistTimeSlotsViewModel(
            ApplicationContext context)
        {
            _context = context;

            Specializations =
                new ObservableCollection<Specialization>(
                    context.Session.CurrentPsychologist!
                        .Specializations
                        .Where(s => s.Active));

            CreateCommand =
                new RelayCommand(_ => Execute(Create));

            DeactivateCommand =
                new RelayCommand(_ => Execute(Deactivate));

            RefreshCommand =
                new RelayCommand(_ => Execute(Refresh));

            Execute(Refresh);
        }

        private void Refresh()
        {
            var slots = _context.TimeSlots.GetMyTimeSlots();

            var bookings = _context.Bookings.GetMyConsultations();

            var bookingsBySlot = bookings.ToLookup(
                b => b.TimeSlot.IdentificationNumber);

            SelectedTimeSlot = null;

            TimeSlots.Clear();

            foreach (var slot in slots.OrderBy(s => s.StartTime))
            {
                var slotBookings = bookingsBySlot[
                    slot.IdentificationNumber].ToList();

                TimeSlots.Add(
                    new PsychologistTimeSlotRow(
                        slot,
                        slotBookings));
            }
        }

        private void Create()
        {
            if (SelectedSpecialization == null)
            {
                Message = "Válasszon szakterületet!";
                return;
            }

            if (!SelectedDate.HasValue)
            {
                Message = "Válasszon dátumot!";
                return;
            }

            if (!int.TryParse(DurationMinutes, out int duration)
                || duration <= 0)
            {
                Message = "Érvénytelen időtartam!";
                return;
            }

            if (!decimal.TryParse(Price, out decimal price)
                || price <= 0)
            {
                Message = "Érvénytelen ár!";
                return;
            }

            DateTime startTime =
                SelectedDate.Value.Date.Add(SelectedTime);

            _context.TimeSlots.Create(
                SelectedSpecialization.IdentificationNumber,
                startTime,
                duration,
                SelectedConsultationType,
                price);

            Refresh();

            Message = "Az idősáv sikeresen létrejött.";
        }

        private void Deactivate()
        {
            if (SelectedTimeSlot == null)
            {
                Message = "Válasszon ki egy idősávot!";
                return;
            }

            _context.TimeSlots.Deactivate(
                SelectedTimeSlot.Slot.IdentificationNumber);

            Refresh();

            Message = "Az idősáv sikeresen inaktiválva.";
        }

        private void Execute(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }
    }
}