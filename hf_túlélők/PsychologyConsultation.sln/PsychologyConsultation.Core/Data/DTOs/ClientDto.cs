namespace PsychologyConsultation.Core.Data.DTOs
{
    public class ClientDto
    {
        public string ClientId { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }
    }
}