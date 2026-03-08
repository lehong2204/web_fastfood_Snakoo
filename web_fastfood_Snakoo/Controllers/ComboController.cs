using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using web_fastfood_Snakoo.Data;

namespace web_fastfood_Snakoo.Controllers
{
    public class ComboController : Controller
    {
        private readonly FastFoodDbContext _context;

        public ComboController(FastFoodDbContext context)
        {
            _context = context;
        }

        // LIST
        public async Task<IActionResult> Index()
        {
            var combos = await _context.Combos
                .Where(c => c.IsActive)
                .ToListAsync();

            return View(combos);
        }

        // DETAILS ✅
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var combo = await _context.Combos
                .Include(c => c.ComboPriceHistories)
                .Include(c => c.ComboReviews)
                    .ThenInclude(r => r.User)
                .Include(c => c.ComboDetails)
                    .ThenInclude(cd => cd.Food)
                .FirstOrDefaultAsync(c => c.ComboId == id && c.IsActive);

            if (combo == null)
                return NotFound();

            return View(combo);
        }
    }
}
