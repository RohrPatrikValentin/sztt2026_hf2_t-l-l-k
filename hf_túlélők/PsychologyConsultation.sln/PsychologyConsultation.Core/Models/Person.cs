using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologyConsultation.Core.Models
{
    public abstract class Person
    {
        public string IdentificationNumber { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }

        public Person(string identificationNumber, string name, string email, string? phoneNumber = null)
        {
            IdentificationNumber = identificationNumber;
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
        }   

    }
}
    