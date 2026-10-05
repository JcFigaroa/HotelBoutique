using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.Lodger
{
    public class CreateAccountDto
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateOnly Birthdate { get; set; }
       
        public string Email { get; set; }
        public string Password { get; set; } 
    }
}
