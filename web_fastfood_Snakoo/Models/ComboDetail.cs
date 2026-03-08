namespace web_fastfood_Snakoo.Models
{
    public class ComboDetail
    {
        public int ComboId { get; set; }
        public int FoodId { get; set; }
        public int Quantity { get; set; }

        public Combo Combo { get; set; }
        public Food Food { get; set; }
    }
}
