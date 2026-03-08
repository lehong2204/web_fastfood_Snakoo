namespace web_fastfood_Snakoo.Models
{
    public class Combo
    {
        public int ComboId { get; set; }
        public string ComboName { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public bool IsActive { get; set; }

        public ICollection<ComboDetail> ComboDetails { get; set; }
        public ICollection<ComboReview> ComboReviews { get; set; }
        public ICollection<ComboPriceHistory> ComboPriceHistories { get; set; }
    }
}
