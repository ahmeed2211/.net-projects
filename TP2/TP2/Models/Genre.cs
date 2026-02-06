using System.ComponentModel.DataAnnotations;

namespace TP2.Models
{
    public class Genre
    {
        public Guid Id { get ;set ; }

        [Required(ErrorMessage = "The name of the genre is required")]
        [EnumDataType(typeof(GenreNames), ErrorMessage = "Invalid genre")]
        public GenreNames Name { get; set; }
        public enum GenreNames
        {
            Horror,
            Comedy,
            Romance,
            ScienceFiction,
            Mistery,
        }
    }
}
