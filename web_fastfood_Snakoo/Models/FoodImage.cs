namespace web_fastfood_Snakoo.Models
{
    public class FoodImage
    {
        public int FoodImageId { get; set; }
        public int FoodId { get; set; }
        public string ImageUrl { get; set; }

        public Food Food { get; set; }
    }
}
