using System;
using System.Linq;
using System.Collections.ObjectModel;
using System.Windows.Input;
using PsychologyConsultation.Core.Data;
using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Core.Models;
using PsychologyConsultation.UI.Commands;

namespace PsychologyConsultation.UI.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly ApplicationContext _context;

        private Role _selectedRole = Role.Client;

        private Person? _selectedUser;

        private string _errorMessage = string.Empty;

        public event Action? LoginSucceeded;

        public ObservableCollection<Role> Roles { get; }
            = new ObservableCollection<Role>
            {
                Role.Client,
                Role.Psychologist,
                Role.Admin
            };

        public ObservableCollection<Person> Users { get; }
            = new ObservableCollection<Person>();

        public ICommand LoginCommand { get; }

        public Role SelectedRole
        {
            get => _selectedRole;
            set
            {
                if (SetProperty(ref _selectedRole, value))
                {
                    RefreshUsers();

                    OnPropertyChanged(nameof(IsUserSelectionEnabled));
                }
            }
        }

        public Person? SelectedUser
        {
            get => _selectedUser;
            set => SetProperty(ref _selectedUser, value);
        }

        public bool IsUserSelectionEnabled =>
            SelectedRole != Role.Admin;

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public LoginViewModel(ApplicationContext context)
        {
            _context = context;

            LoginCommand = new RelayCommand(
                _ => Login());

            RefreshUsers();
        }

        private void RefreshUsers()
        {
            SelectedUser = null;

            Users.Clear();

            ErrorMessage = string.Empty;

            switch (SelectedRole)
            {
                case Role.Client:

                    foreach (var client in
                        _context.Repositories.Clients.GetAll())
                    {
                        Users.Add(client);
                    }

                    break;

                case Role.Psychologist:

                    foreach (var psychologist in
                        _context.Repositories.Psychologists
                            .GetAll()
                            .Where(p => p.Active))
                    {
                        Users.Add(psychologist);
                    }

                    break;

                case Role.Admin:
                    break;
            }
        }

        private void Login()
        {
            try
            {
                ErrorMessage = string.Empty;

                if (SelectedRole != Role.Admin &&
                    SelectedUser == null)
                {
                    ErrorMessage =
                        "Válassz ki egy felhasználót!";

                    return;
                }

                switch (SelectedRole)
                {
                    case Role.Client:

                        _context.Session.LoginAsClient(
                            SelectedUser!.IdentificationNumber);

                        break;

                    case Role.Psychologist:

                        _context.Session.LoginAsPsychologist(
                            SelectedUser!.IdentificationNumber);

                        break;

                    case Role.Admin:

                        _context.Session.LoginAsAdmin();

                        break;
                }

                LoginSucceeded?.Invoke();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }
    }
}