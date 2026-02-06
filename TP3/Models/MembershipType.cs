using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using System.ComponentModel.DataAnnotations;

namespace TP3.Models
{
    public class MembershipType
    {
        [Key]
        public int Id {  get; set; }
        public float SignUpFee { get; set; }
        public int DurationInMonths { get; set; }
        public float DiscountRate { get; set; }
        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    }
}
