
namespace TP2.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Movie> LikedMovies { get; set; }
        public Customer()
        {
            LikedMovies = new List<Movie>();
        }
    }
}
