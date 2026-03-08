namespace web_fastfood_Snakoo.Models
{
    public class Food
    {
        public int FoodId { get; set; }
        public string FoodName { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public int CategoryId { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public bool IsActive { get; set; }

        public Category Category { get; set; }
        public ICollection<FoodReview> FoodReviews { get; set; }
        public ICollection<FoodPriceHistory> FoodPriceHistories { get; set; }
        public ICollection<FoodImage> FoodImages { get; set; }
    }
}
