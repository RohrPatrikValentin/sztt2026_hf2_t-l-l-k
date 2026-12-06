using System;
using System.Collections.ObjectModel;
using System.Linq;
using PsychologyConsultation.Core.Data;
using PsychologyConsultation.Core.Models;
using PsychologyConsultation.UI.Commands;

namespace PsychologyConsultation.UI.ViewModels
{
    public class WaitingListViewModel : ViewModelBase
    {
        private readonly ApplicationContext _context;

        public ObservableCollection<Psychologist> Psychologists { get; }
        public ObservableCollection<Specialization> Specializations { get; }

        public ObservableCollection<WaitingListEntry> Entries { get; }
            = new ObservableCollection<WaitingListEntry>();

        public DateTimeOffset MinDate => DateTimeOffset.Now.Date;

        public Psychologist? SelectedPsychologist { get; set; }
        public Specialization? SelectedSpecialization { get; set; }

        public DateTimeOffset? PreferredStartDate { get; set; }
            = DateTimeOffset.Now.Date;

        public DateTimeOffset? PreferredEndDate { get; set; }
            = DateTimeOffset.Now.Date.AddDays(7);

        public WaitingListEntry? SelectedEntry { get; set; }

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

        public RelayCommand JoinCommand { get; }
        public RelayCommand CancelCommand { get; }

        public WaitingListViewModel(ApplicationContext context)
        {
            _context = context;

            Psychologists = new ObservableCollection<Psychologist>(
                _context.Repositories.Psychologists.GetAll()
                    .Where(p => p.Active));

            Specializations = new ObservableCollection<Specialization>(
                _context.Repositories.Specializations.GetAll()
                    .Where(s => s.Active));

            JoinCommand = new RelayCommand(_ => Join());
            CancelCommand = new RelayCommand(_ => Cancel());

            Refresh();
        }

        private void Refresh()
        {
            Entries.Clear();

            foreach (var entry in _context.WaitingList.GetMyEntries())
            {
                Entries.Add(entry);
            }
        }

        private void Join()
        {
            if (PreferredStartDate == null || PreferredEndDate == null)
            {
                Message = "Mindkét dátum megadása kötelező.";
                return;
            }

            try
            {
                _context.WaitingList.Join(
                    SelectedPsychologist?.IdentificationNumber,
                    SelectedSpecialization?.IdentificationNumber,
                    DateOnly.FromDateTime(PreferredStartDate.Value.DateTime),
                    DateOnly.FromDateTime(PreferredEndDate.Value.DateTime));

                Refresh();

                Message = "Sikeres várólistás jelentkezés.";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }

        private void Cancel()
        {
            if (SelectedEntry == null)
            {
                Message = "Válassz ki egy jelentkezést!";
                return;
            }

            try
            {
                _context.WaitingList.Cancel(
                    SelectedEntry.IdentificationNumber);

                Refresh();

                Message = "A várólistás jelentkezés törölve.";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }
    }
}