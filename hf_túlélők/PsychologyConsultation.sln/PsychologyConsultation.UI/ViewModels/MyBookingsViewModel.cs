using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using PsychologyConsultation.Core.Data;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Core.Models;
using PsychologyConsultation.UI.Commands;

namespace PsychologyConsultation.UI.ViewModels
{
    public class MyBookingsViewModel : ViewModelBase
    {
        private readonly ApplicationContext _context;

        private Booking? _selectedBooking;
        private string _message = string.Empty;

        public ObservableCollection<Booking> Bookings { get; }
            = new();

        public ICommand RefreshCommand { get; }
        public ICommand CancelCommand { get; }

        public Booking? SelectedBooking
        {
            get => _selectedBooking;
            set
            {
                if (SetProperty(ref _selectedBooking, value))
                {
                    (CancelCommand as RelayCommand)?
                        .RaiseCanExecuteChanged();
                }
            }
        }

        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        public MyBookingsViewModel(ApplicationContext context)
        {
            _context = context;

            RefreshCommand = new RelayCommand(
                _ => LoadBookings());

            CancelCommand = new RelayCommand(
                _ => CancelBooking(),
                _ => SelectedBooking?.Status ==
                     BookingStatus.Confirmed);

            LoadBookings();
        }

        private void LoadBookings()
        {
            try
            {
                SelectedBooking = null;
                Bookings.Clear();

                foreach (var booking in
                    _context.Bookings.GetMyBookings())
                {
                    Bookings.Add(booking);
                }

                Message = $"{Bookings.Count} foglalás.";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }

        private void CancelBooking()
        {
            if (SelectedBooking == null)
                return;

            try
            {
                var notifications = _context.Bookings.Cancel(
                    SelectedBooking.IdentificationNumber);

                LoadBookings();

                Message = "Sikeres lemondás.";

                foreach (var notification in notifications)
                {
                    Message += Environment.NewLine + notification;
                }
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }
    }
}