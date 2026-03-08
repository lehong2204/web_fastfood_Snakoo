namespace web_fastfood_Snakoo.Models
{
    public class ComboReview
    {
        public int ComboReviewId { get; set; }
        public int ComboId { get; set; }
        public int UserId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }

        public Combo Combo { get; set; }
        public User User { get; set; }
    }
}
