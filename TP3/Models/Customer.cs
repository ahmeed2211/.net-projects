
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;


namespace TP3.Models
{
    public class Customer
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int MembershipTypeId { get; set; }

        [BindNever]
     
        public MembershipType? MembershipType { get; set; }
        [BindNever]
   
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}


