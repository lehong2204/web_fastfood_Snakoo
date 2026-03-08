namespace web_fastfood_Snakoo.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Food> Foods { get; set; }
    }
}
