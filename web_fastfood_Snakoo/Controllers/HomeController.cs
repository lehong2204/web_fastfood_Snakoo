using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using web_fastfood_Snakoo.Data;
using web_fastfood_Snakoo.Models;

namespace web_fastfood_Snakoo.Controllers
{
    public class HomeController : Controller
    {
        private readonly FastFoodDbContext _context;

        public HomeController(FastFoodDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            // ===== LẤY CATEGORY =====
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .ToListAsync();

            ViewBag.Categories = categories;

            // ===== LẤY FOOD =====
            var foodsQuery = _context.Foods
                .Include(f => f.FoodPriceHistories)
                .Where(f => f.IsActive);

            if (categoryId.HasValue)
            {
                foodsQuery = foodsQuery
                    .Where(f => f.CategoryId == categoryId);
            }

            var foods = await foodsQuery.ToListAsync();

            // ===== LẤY COMBO =====
            var combos = await _context.Combos
                .Where(c => c.IsActive)
                .ToListAsync();

            ViewBag.Combos = combos;

            // ===== HOT ITEMS (Food + Combo) =====
            // HOT ITEMS (Food + Combo)
            var hotFoods = await _context.Foods
                .Where(f => f.IsActive)
                .ToListAsync();

            var hotCombos = await _context.Combos
                .Where(c => c.IsActive)
                .ToListAsync();

            var hotItems = new List<object>();
            hotItems.AddRange(hotFoods);
            hotItems.AddRange(hotCombos);

            ViewBag.HotItems = hotItems;

            return View(foods);
        }
    }
}