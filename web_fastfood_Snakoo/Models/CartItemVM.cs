namespace web_fastfood_Snakoo.Models
{
    public class CartItemVM
    {
        public int Id { get; set; }          // FoodId hoặc ComboId
        public string Name { get; set; }
        public string Image { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Type { get; set; }     // "Food" hoặc "Combo"
    }
}
