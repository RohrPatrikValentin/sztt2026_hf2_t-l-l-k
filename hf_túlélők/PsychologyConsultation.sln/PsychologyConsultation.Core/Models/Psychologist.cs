using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologyConsultation.Core.Models
{
    public class Psychologist : Person
    {
        public List<Specialization> Specializations { get; set; }
        public bool Active { get; set; }
        public Psychologist(string identificationNumber, string name, string email, string? phoneNumber, List<Specialization> specializations, bool active = true) : base(identificationNumber, name, email, phoneNumber)
        {
            Specializations = specializations;
            Active = active;
        }
    }
}
