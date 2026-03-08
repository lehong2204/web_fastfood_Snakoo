namespace web_fastfood_Snakoo.Models
{
    public class OrderDetail
    {
        //public int OrderDetailId { get; set; }
        //public int OrderId { get; set; }
        //public int FoodId { get; set; }
        //public int Quantity { get; set; }
        //public decimal Price { get; set; }

        //public Order Order { get; set; }
        //public Food Food { get; set; }
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public int? FoodId { get; set; }     // ← Phải là int? (nullable) để chấp nhận null
        public int? ComboId { get; set; } // Nếu có Combo thì thêm
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public Order Order { get; set; }
        public Food Food { get; set; }
        public Combo Combo { get; set; }
    }
}
