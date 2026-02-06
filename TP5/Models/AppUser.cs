using Microsoft.AspNetCore.Identity;
using System.Globalization;
using System.Net.Mail;


namespace TP5.Models
{
    public class AppUser : IdentityUser
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }
        public string Professions { get; set; } 


    }
}
