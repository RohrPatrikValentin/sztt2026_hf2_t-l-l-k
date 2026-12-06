using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologyConsultation.Core.Models
{
    public class Client : Person
    {
        public Client(
     string identificationNumber,
     string name,
     string email,
     string? phoneNumber)
     : base(identificationNumber, name, email, phoneNumber)
        {
        }
    }
}
