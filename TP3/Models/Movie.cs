namespace TP3.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? ImageFile { get; set; }
        public DateTime? AdditionDate { get; set; }
        public Genre? Genre { get; set; }
        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    }
}
