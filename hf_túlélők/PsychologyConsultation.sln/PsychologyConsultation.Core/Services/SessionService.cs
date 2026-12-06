using PsychologyConsultation.Core.Enums;
using PsychologyConsultation.Core.Models;
using PsychologyConsultation.Core.Repositories;
using PsychologyConsultation.Core.Exceptions;

namespace PsychologyConsultation.Core.Services
{
    public class SessionService
    {
        private readonly RepositoryContext _repositories;

        public Role? CurrentRole { get; private set; }

        public Client? CurrentClient { get; private set; }

        public Psychologist? CurrentPsychologist { get; private set; }

        public bool IsLoggedIn => CurrentRole.HasValue;

        public SessionService(RepositoryContext repositories)
        {
            _repositories = repositories;
        }

        public void LoginAsAdmin()
        {
            Logout();

            CurrentRole = Role.Admin;
        }

        public void LoginAsClient(string clientId)
        {
            var client = _repositories.Clients.GetById(clientId)
                ?? throw new BusinessException(
                    "A kliens nem található.");

            Logout();

            CurrentClient = client;
            CurrentRole = Role.Client;
        }

        public void LoginAsPsychologist(string psychologistId)
        {
            var psychologist =
                _repositories.Psychologists.GetById(psychologistId)
                ?? throw new BusinessException(
                    "A pszichológus nem található.");

            Logout();

            CurrentPsychologist = psychologist;
            CurrentRole = Role.Psychologist;
        }

        public void Logout()
        {
            CurrentRole = null;
            CurrentClient = null;
            CurrentPsychologist = null;
        }

        public void RequireRole(Role role)
        {
            if (CurrentRole != role)
            {
                throw new BusinessException(
                    "Nincs jogosultságod ehhez a művelethez.");
            }
        }
    }
}