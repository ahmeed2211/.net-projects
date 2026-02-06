using System.ComponentModel.DataAnnotations;

namespace TP2.Models
{
    public class Movie
    {
        [Key]

        public int Id { get ;set ; }
        [Required(ErrorMessage ="The name of the movie is required")]
        public string Name { get; set; }
        public Guid Genre{ get; set; }
        public Movie()
        {
           
        }
    }
}
