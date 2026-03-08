namespace web_fastfood_Snakoo.Models
{
    public class FoodReview
    {
        public int FoodReviewId { get; set; }
        public int FoodId { get; set; }
        public int UserId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }

        public Food Food { get; set; }
        public User User { get; set; }
    }
}
