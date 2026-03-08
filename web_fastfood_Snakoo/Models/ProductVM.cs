namespace web_fastfood_Snakoo.Models
{
    public class ProductVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }
        public string Type { get; set; }
        public int? CategoryId { get; set; }
        public decimal? OldPrice { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }
}
