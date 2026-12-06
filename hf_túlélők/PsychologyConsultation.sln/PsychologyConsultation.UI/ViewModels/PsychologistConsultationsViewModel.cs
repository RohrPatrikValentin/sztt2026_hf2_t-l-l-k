using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using PsychologyConsultation.Core.Data;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Core.Models;
using PsychologyConsultation.UI.Commands;

namespace PsychologyConsultation.UI.ViewModels
{
    public class PsychologistConsultationsViewModel : ViewModelBase
    {
        private readonly ApplicationContext _context;

        public ObservableCollection<Booking> Bookings { get; }
            = new();

        private Booking? _selectedBooking;

        public Booking? SelectedBooking
        {
            get => _selectedBooking;
            set
            {
                _selectedBooking = value;
                OnPropertyChanged(nameof(SelectedBooking));
            }
        }

        private string _message = string.Empty;

        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged(nameof(Message));
            }
        }

        public ICommand CompleteCommand { get; }
        public ICommand NoShowCommand { get; }
        public ICommand RefreshCommand { get; }

        public PsychologistConsultationsViewModel(
            ApplicationContext context)
        {
            _context = context;

            CompleteCommand =
                new RelayCommand(_ => Complete());

            NoShowCommand =
                new RelayCommand(_ => MarkAsNoShow());

            RefreshCommand =
                new RelayCommand(_ => Refresh());

            Refresh();
        }

        private void Refresh()
        {
            try
            {
                SelectedBooking = null;

                Bookings.Clear();

                foreach (var booking in _context.Bookings
                             .GetMyActiveBookings())
                {
                    Bookings.Add(booking);
                }
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }

        private void Complete()
        {
            try
            {
                if (SelectedBooking == null)
                {
                    Message = "Válasszon ki egy konzultációt!";
                    return;
                }

                if (SelectedBooking.Status != BookingStatus.Confirmed)
                {
                    Message = "A konzultáció állapota nem módosítható.";
                    return;
                }

                _context.Bookings.Complete(
                    SelectedBooking.IdentificationNumber);

                Refresh();

                Message = "A konzultáció sikeresen teljesítettnek jelölve.";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }

        private void MarkAsNoShow()
        {
            try
            {
                if (SelectedBooking == null)
                {
                    Message = "Válasszon ki egy konzultációt!";
                    return;
                }

                if (SelectedBooking.Status != BookingStatus.Confirmed)
                {
                    Message = "A konzultáció állapota nem módosítható.";
                    return;
                }

                _context.Bookings.MarkAsNoShow(
                    SelectedBooking.IdentificationNumber);

                Refresh();

                Message = "A kliens nem jelent meg.";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }
    }
}