using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologyConsultation.Core.Models
{
    public class Specialization
    {
        public string IdentificationNumber { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public Specialization(string identificationNumber, string name, string description, bool active = true)
        {
            IdentificationNumber = identificationNumber;
            Name = name;
            Description = description;
            Active = active;
        }
    }
}
