using System.ComponentModel.DataAnnotations.Schema;

namespace web_fastfood_Snakoo.Models
{
    public class ComboPriceHistory
    {
        public int ComboPriceHistoryId { get; set; }

        public int ComboId { get; set; }

        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }

        public DateTime ChangedAt { get; set; }

        public int? ChangedBy { get; set; }   // FK đúng với CSDL
        public string? Note { get; set; }

        public Combo Combo { get; set; }

        [ForeignKey("ChangedBy")]
        public User ChangedByUser { get; set; }
    }
}
