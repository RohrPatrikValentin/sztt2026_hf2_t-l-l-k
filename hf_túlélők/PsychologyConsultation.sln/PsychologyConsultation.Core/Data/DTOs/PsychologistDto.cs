using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologyConsultation.Core.Data.DTOs
{
    public class PsychologistDto
    {
        public string PsychologistId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; } = string.Empty;
        public List<string> SpecializationIds { get; set; } = new List<string>();
        public bool Active { get; set; }    


    }
}
