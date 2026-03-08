//namespace web_fastfood_Snakoo.Models
//{
//    public class FoodPriceHistory
//    {
//        public int FoodPriceHistoryId { get; set; }
//        public int FoodId { get; set; }
//        public decimal OldPrice { get; set; }
//        public decimal NewPrice { get; set; }
//        public DateTime ChangedAt { get; set; }
//        public int? ChangedBy { get; set; }
//        public string Note { get; set; }

//        public Food Food { get; set; }
//        public User ChangedByUser { get; set; }
//    }
//}
using System.ComponentModel.DataAnnotations.Schema;

namespace web_fastfood_Snakoo.Models
{
    public class FoodPriceHistory
    {
        public int FoodPriceHistoryId { get; set; }

        public int FoodId { get; set; }

        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }

        public DateTime ChangedAt { get; set; }

        public int? ChangedBy { get; set; }
        public string? Note { get; set; }

        public Food Food { get; set; }

        [ForeignKey(nameof(ChangedBy))]
        public User ChangedByUser { get; set; }
    }
}
