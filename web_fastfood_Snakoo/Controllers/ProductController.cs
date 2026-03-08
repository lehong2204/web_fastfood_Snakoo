//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using web_fastfood_Snakoo.Data;
//using web_fastfood_Snakoo.Models;

//namespace web_fastfood_Snakoo.Controllers
//{
//    public class ProductController : Controller
//    {
//        private readonly FastFoodDbContext _context;

//        public ProductController(FastFoodDbContext context)
//        {
//            _context = context;
//        }

//        // ================== LIST ==================
//        public IActionResult Index(string type, int page = 1, int pageSize = 16)
//        {
//            var query = GetAllProducts();

//            if (!string.IsNullOrEmpty(type))
//                query = query.Where(x => x.Type == type);

//            int total = query.Count();

//            var products = query
//                .OrderByDescending(x => x.Id)
//                .Skip((page - 1) * pageSize)
//                .Take(pageSize)
//                .ToList();

//            ViewBag.Page = page;
//            ViewBag.HasMore = total > page * pageSize;
//            ViewBag.CurrentType = type;

//            return View("List", products);
//        }

//        // ================== LOAD MORE ==================
//        public IActionResult LoadMore(string type, int page = 1, int pageSize = 16)
//        {
//            var query = GetAllProducts();

//            if (!string.IsNullOrEmpty(type))
//                query = query.Where(x => x.Type == type);

//            var products = query
//                .OrderByDescending(x => x.Id)
//                .Skip((page - 1) * pageSize)
//                .Take(pageSize)
//                .ToList();

//            return PartialView("_ProductItems", products);
//        }

//        // ================== GET ALL ==================
//        private IQueryable<ProductVM> GetAllProducts()
//        {
//            var foods = _context.Foods
//                .Where(f => f.IsActive)
//                .Select(f => new ProductVM
//                {
//                    Id = f.FoodId,
//                    Name = f.FoodName,
//                    Price = f.Price,
//                    Image = f.Image,

//                    // ===== LOẠI =====
//                    Type =
//                        f.FoodName.Contains("Burger") ? "Burger" :
//                        f.FoodName.Contains("Gà") ? "Ga" :
//                        f.FoodName.Contains("Mỳ") ? "My" :
//                        "Food",

//                    // ===== RATING =====
//                    AverageRating = f.AverageRating,
//                    ReviewCount = f.ReviewCount,

//                    // ===== OLD PRICE =====
//                    OldPrice = f.FoodPriceHistories
//                        .OrderByDescending(p => p.ChangedAt)
//                        .Select(p => (decimal?)p.OldPrice)
//                        .FirstOrDefault()
//                });

//            var combos = _context.Combos
//                .Where(c => c.IsActive)
//                .Select(c => new ProductVM
//                {
//                    Id = c.ComboId,
//                    Name = c.ComboName,
//                    Price = c.Price,
//                    Image = c.Image,
//                    Type = "Combo",

//                    // combo chưa có rating → cho 0
//                    AverageRating = 0,
//                    ReviewCount = 0,
//                    OldPrice = null
//                });

//            return foods.Concat(combos);
//        }
//    }
//}
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using web_fastfood_Snakoo.Data;
//using web_fastfood_Snakoo.Models;

//namespace web_fastfood_Snakoo.Controllers
//{
//    public class ProductController : Controller
//    {
//        private readonly FastFoodDbContext _context;

//        public ProductController(FastFoodDbContext context)
//        {
//            _context = context;
//        }

//        // ================== LIST ==================
//        public IActionResult Index(string type, string sort, int page = 1, int pageSize = 16)
//        {
//            var query = GetAllProducts();

//            if (!string.IsNullOrEmpty(type))
//                query = query.Where(x => x.Type == type);

//            query = ApplySort(query, sort);

//            int total = query.Count();

//            var products = query
//                .Skip((page - 1) * pageSize)
//                .Take(pageSize)
//                .ToList();

//            ViewBag.TotalProducts = total;   // THÊM DÒNG NÀY
//            ViewBag.Page = page;
//            ViewBag.HasMore = total > page * pageSize;
//            ViewBag.CurrentType = type;
//            ViewBag.CurrentSort = sort;

//            return View("List", products);
//        }

//        // ================== LOAD MORE ==================
//        public IActionResult LoadMore(string type, string sort, int page = 1, int pageSize = 16)
//        {
//            var query = GetAllProducts();

//            if (!string.IsNullOrEmpty(type))
//                query = query.Where(x => x.Type == type);

//            query = ApplySort(query, sort);

//            var products = query
//                .Skip((page - 1) * pageSize)
//                .Take(pageSize)
//                .ToList();

//            return PartialView("_ProductItems", products);
//        }

//        // ================== SORT ==================
//        private IQueryable<ProductVM> ApplySort(IQueryable<ProductVM> query, string sort)
//        {
//            return sort switch
//            {
//                "price_asc" => query.OrderBy(x => x.Price),
//                "price_desc" => query.OrderByDescending(x => x.Price),
//                "rating" => query.OrderByDescending(x => x.AverageRating),
//                _ => query.OrderByDescending(x => x.Id)
//            };
//        }

//        // ================== GET ALL ==================
//        private IQueryable<ProductVM> GetAllProducts()
//        {
//            var foods = _context.Foods
//                .Where(f => f.IsActive)
//                .Select(f => new ProductVM
//                {
//                    Id = f.FoodId,
//                    Name = f.FoodName,
//                    Price = f.Price,
//                    Image = f.Image,

//                    Type =
//                        f.FoodName.Contains("Burger") ? "Burger" :
//                        f.FoodName.Contains("Gà") ? "Ga" :
//                        f.FoodName.Contains("Mỳ") ? "My" :
//                        "Food",

//                    AverageRating = f.AverageRating,
//                    ReviewCount = f.ReviewCount,

//                    OldPrice = f.FoodPriceHistories
//                        .OrderByDescending(p => p.ChangedAt)
//                        .Select(p => (decimal?)p.OldPrice)
//                        .FirstOrDefault()
//                });

//            var combos = _context.Combos
//                .Where(c => c.IsActive)
//                .Select(c => new ProductVM
//                {
//                    Id = c.ComboId,
//                    Name = c.ComboName,
//                    Price = c.Price,
//                    Image = c.Image,
//                    Type = "Combo",
//                    AverageRating = 0,
//                    ReviewCount = 0,
//                    OldPrice = null
//                });

//            return foods.Concat(combos);
//        }
//    }
//}
//using Microsoft.AspNetCore.Mvc;
//using web_fastfood_Snakoo.Data;
//using web_fastfood_Snakoo.Models;

//namespace web_fastfood_Snakoo.Controllers
//{
//    public class ProductController : Controller
//    {
//        private readonly FastFoodDbContext _context;

//        public ProductController(FastFoodDbContext context)
//        {
//            _context = context;
//        }

//        // ================== LIST ==================
//        public IActionResult Index(string type, int? categoryId, string sort, int page = 1, int pageSize = 16)
//        {
//            var query = GetAllProducts();

//            // lọc theo type (Burger, Combo...)
//            if (!string.IsNullOrEmpty(type))
//                query = query.Where(x => x.Type == type);

//            // ⭐ lọc theo category hoặc nhóm category
//            if (categoryId.HasValue)
//            {
//                if (categoryId == 100) // ĐỒ ĂN (group)
//                {
//                    query = query.Where(x =>
//                        x.CategoryId == 1 ||   // Burger
//                        x.CategoryId == 2 ||   // Gà rán
//                        x.CategoryId == 3 ||   // Pizza
//                        x.CategoryId == 5      // Món phụ
//                    );
//                }
//                else if (categoryId == 200) // NƯỚC UỐNG (group)
//                {
//                    query = query.Where(x => x.CategoryId == 4);
//                }
//                else
//                {
//                    query = query.Where(x => x.CategoryId == categoryId);
//                }
//            }

//            query = ApplySort(query, sort);

//            int total = query.Count();

//            var products = query
//                .Skip((page - 1) * pageSize)
//                .Take(pageSize)
//                .ToList();

//            ViewBag.TotalProducts = total;
//            ViewBag.Page = page;
//            ViewBag.HasMore = total > page * pageSize;
//            ViewBag.CurrentType = type;
//            ViewBag.CurrentCategory = categoryId;
//            ViewBag.CurrentSort = sort;

//            return View("List", products);
//        }

//        // ================== LOAD MORE ==================
//        public IActionResult LoadMore(string type, int? categoryId, string sort, int page = 1, int pageSize = 16)
//        {
//            var query = GetAllProducts();

//            if (!string.IsNullOrEmpty(type))
//                query = query.Where(x => x.Type == type);

//            if (categoryId.HasValue)
//            {
//                if (categoryId == 100)
//                {
//                    query = query.Where(x =>
//                        x.CategoryId == 1 ||
//                        x.CategoryId == 2 ||
//                        x.CategoryId == 3 ||
//                        x.CategoryId == 5
//                    );
//                }
//                else if (categoryId == 200)
//                {
//                    query = query.Where(x => x.CategoryId == 4);
//                }
//                else
//                {
//                    query = query.Where(x => x.CategoryId == categoryId);
//                }
//            }

//            query = ApplySort(query, sort);

//            var products = query
//                .Skip((page - 1) * pageSize)
//                .Take(pageSize)
//                .ToList();

//            return PartialView("_ProductItems", products);
//        }

//        // ================== SORT ==================
//        private IQueryable<ProductVM> ApplySort(IQueryable<ProductVM> query, string sort)
//        {
//            return sort switch
//            {
//                "price_asc" => query.OrderBy(x => x.Price),
//                "price_desc" => query.OrderByDescending(x => x.Price),
//                "rating" => query.OrderByDescending(x => x.AverageRating),
//                _ => query.OrderByDescending(x => x.Id)
//            };
//        }

//        // ================== GET ALL ==================
//        private IQueryable<ProductVM> GetAllProducts()
//        {
//            var foods = _context.Foods
//                .Where(f => f.IsActive)
//                .Select(f => new ProductVM
//                {
//                    Id = f.FoodId,
//                    Name = f.FoodName,
//                    Price = f.Price,
//                    Image = f.Image,
//                    CategoryId = f.CategoryId,

//                    Type =
//                        f.FoodName.Contains("Burger") ? "Burger" :
//                        f.FoodName.Contains("Gà") ? "Ga" :
//                        f.FoodName.Contains("Mỳ") ? "My" :
//                        "Food",

//                    AverageRating = f.AverageRating,
//                    ReviewCount = f.ReviewCount,

//                    OldPrice = f.FoodPriceHistories
//                        .OrderByDescending(p => p.ChangedAt)
//                        .Select(p => (decimal?)p.OldPrice)
//                        .FirstOrDefault()
//                });

//            var combos = _context.Combos
//                .Where(c => c.IsActive)
//                .Select(c => new ProductVM
//                {
//                    Id = c.ComboId,
//                    Name = c.ComboName,
//                    Price = c.Price,
//                    Image = c.Image,
//                    CategoryId = null,
//                    Type = "Combo",
//                    AverageRating = 0,
//                    ReviewCount = 0,
//                    OldPrice = null
//                });

//            return foods.Concat(combos);
//        }
//    }
//}
using Microsoft.AspNetCore.Mvc;
using web_fastfood_Snakoo.Data;
using web_fastfood_Snakoo.Models;

namespace web_fastfood_Snakoo.Controllers
{
    public class ProductController : Controller
    {
        private readonly FastFoodDbContext _context;

        public ProductController(FastFoodDbContext context)
        {
            _context = context;
        }

        // ================== LIST ==================
        public IActionResult Index(string type, int? categoryId, string sort, string keyword, int page = 1, int pageSize = 16)
        {
            var query = GetAllProducts();

            query = ApplyFilter(query, type, categoryId, keyword);
            query = ApplySort(query, sort);

            int total = query.Count();

            var products = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalProducts = total;
            ViewBag.Page = page;
            ViewBag.HasMore = total > page * pageSize;
            ViewBag.CurrentType = type;
            ViewBag.CurrentCategory = categoryId;
            ViewBag.CurrentSort = sort;
            ViewBag.CurrentKeyword = keyword;

            return View("List", products);
        }

        // ================== LOAD MORE ==================
        public IActionResult LoadMore(string type, int? categoryId, string sort, string keyword, int page = 1, int pageSize = 16)
        {
            var query = GetAllProducts();

            query = ApplyFilter(query, type, categoryId, keyword);
            query = ApplySort(query, sort);

            var products = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return PartialView("_ProductItems", products);
        }

        // ================== FILTER ==================
        private IQueryable<ProductVM> ApplyFilter(IQueryable<ProductVM> query, string type, int? categoryId, string keyword)
        {
            if (!string.IsNullOrEmpty(type))
                query = query.Where(x => x.Type == type);

            if (categoryId.HasValue)
            {
                // GROUP ĐỒ ĂN
                if (categoryId == 100)
                {
                    query = query.Where(x =>
                        x.CategoryId == 1 ||
                        x.CategoryId == 2 ||
                        x.CategoryId == 3 ||
                        x.CategoryId == 5
                    );
                }
                // GROUP NƯỚC UỐNG
                else if (categoryId == 200)
                {
                    query = query.Where(x => x.CategoryId == 4);
                }
                else
                {
                    query = query.Where(x => x.CategoryId == categoryId);
                }
            }

            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(x => x.Name.Contains(keyword));

            return query;
        }

        // ================== SORT ==================
        private IQueryable<ProductVM> ApplySort(IQueryable<ProductVM> query, string sort)
        {
            return sort switch
            {
                "price_asc" => query.OrderBy(x => x.Price),
                "price_desc" => query.OrderByDescending(x => x.Price),
                "rating" => query.OrderByDescending(x => x.AverageRating),
                "newest" => query.OrderByDescending(x => x.Id),
                _ => query.OrderByDescending(x => x.Id)
            };
        }

        // ================== GET ALL ==================
        private IQueryable<ProductVM> GetAllProducts()
        {
            var foods = _context.Foods
                .Where(f => f.IsActive)
                .Select(f => new ProductVM
                {
                    Id = f.FoodId,
                    Name = f.FoodName,
                    Price = f.Price,
                    Image = f.Image,
                    CategoryId = f.CategoryId,

                    Type =
                        f.FoodName.Contains("Burger") ? "Burger" :
                        f.FoodName.Contains("Gà") ? "Ga" :
                        f.FoodName.Contains("Mỳ") ? "My" :
                        "Food",

                    AverageRating = f.AverageRating,
                    ReviewCount = f.ReviewCount,

                    OldPrice = f.FoodPriceHistories
                        .OrderByDescending(p => p.ChangedAt)
                        .Select(p => (decimal?)p.OldPrice)
                        .FirstOrDefault()
                });

            var combos = _context.Combos
                .Where(c => c.IsActive)
                .Select(c => new ProductVM
                {
                    Id = c.ComboId,
                    Name = c.ComboName,
                    Price = c.Price,
                    Image = c.Image,
                    CategoryId = null,
                    Type = "Combo",
                    AverageRating = 0,
                    ReviewCount = 0,
                    OldPrice = null
                });

            return foods.Concat(combos);
        }
    }
}