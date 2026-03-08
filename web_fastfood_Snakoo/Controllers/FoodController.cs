//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using web_fastfood_Snakoo.Data;

//namespace web_fastfood_Snakoo.Controllers
//{
//    public class FoodController : Controller
//    {
//        private readonly FastFoodDbContext _context;

//        public FoodController(FastFoodDbContext context)
//        {
//            _context = context;
//        }

//        // LIST
//        public async Task<IActionResult> Index()
//        {
//            var foods = await _context.Foods
//                .Where(f => f.IsActive)
//                .ToListAsync();

//            return View(foods);
//        }

//        // DETAILS ✅ BẮT BUỘC CÓ
//        public async Task<IActionResult> Details(int id)
//        {
//            var food = _context.Foods
//    .Include(f => f.FoodImages)
//    .Include(f => f.FoodReviews)
//        .ThenInclude(r => r.User)
//    .Include(f => f.FoodPriceHistories)
//    .FirstOrDefault(f => f.FoodId == id);

//            if (food == null)
//            {
//                return NotFound();
//            }

//            return View(food);
//        }
//    }
//}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using web_fastfood_Snakoo.Data;

namespace web_fastfood_Snakoo.Controllers
{
    public class FoodController : Controller
    {
        private readonly FastFoodDbContext _context;

        public FoodController(FastFoodDbContext context)
        {
            _context = context;
        }

        // =========================
        // LIST
        // =========================
        public async Task<IActionResult> Index()
        {
            var foods = await _context.Foods
                .ToListAsync();

            return View(foods);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var food = await _context.Foods
                .Include(f => f.FoodPriceHistories)
                .Include(f => f.FoodReviews)
                    .ThenInclude(r => r.User)
                .Include(f => f.FoodImages)
                .FirstOrDefaultAsync(f => f.FoodId == id);

            if (food == null)
                return NotFound();

            return View(food);
        }
        //public async Task<IActionResult> Details(int? id)
        //{
        //    if (id == null)
        //        return NotFound();

        //    var food = await _context.Foods
        //        .Include(f => f.FoodImages)   // chỉ include cái này thôi
        //        .FirstOrDefaultAsync(f => f.FoodId == id);

        //    if (food == null)
        //        return NotFound();

        //    return View(food);
        //}
    }
}