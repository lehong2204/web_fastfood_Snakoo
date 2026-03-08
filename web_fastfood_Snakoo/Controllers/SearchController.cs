using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using web_fastfood_Snakoo.Data;

namespace web_fastfood_Snakoo.Controllers
{
    public class SearchController : Controller
    {
        private readonly FastFoodDbContext _context;

        public SearchController(FastFoodDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Suggest(string q)
        {
            if (string.IsNullOrEmpty(q))
                return Json(new List<object>());

            var foods = await _context.Foods
                .Where(f => f.IsActive && f.FoodName.Contains(q))
                .Select(f => new
                {
                    id = f.FoodId,
                    name = f.FoodName,
                    image = f.Image,
                    type = "food"
                })
                .Take(5)
                .ToListAsync();

            var combos = await _context.Combos
                .Where(c => c.IsActive && c.ComboName.Contains(q))
                .Select(c => new
                {
                    id = c.ComboId,
                    name = c.ComboName,
                    image = c.Image,
                    type = "combo"
                })
                .Take(5)
                .ToListAsync();

            return Json(foods.Concat(combos));
        }
    }
}
