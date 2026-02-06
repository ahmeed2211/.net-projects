namespace TP1FirstApp.Models
{
    public class Customer
    {
        int Id { get; set; }
        public string Name { get; set; }
        List<Movie> LikedMovies { get; set; }

    }
}
