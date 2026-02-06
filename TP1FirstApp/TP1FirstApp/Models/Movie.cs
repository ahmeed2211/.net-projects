using System.ComponentModel.DataAnnotations;

namespace TP1FirstApp.Models
{
    public class Movie
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "The name of the movie is required")]
        public string? Name { get; set; }
    }
}
