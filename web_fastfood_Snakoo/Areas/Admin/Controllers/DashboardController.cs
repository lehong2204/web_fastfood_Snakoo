////using Microsoft.AspNetCore.Mvc;
////using web_fastfood_Snakoo.Data;

////namespace web_fastfood_Snakoo.Areas.Admin.Controllers
////{
////    [Area("Admin")]
////    public class DashboardController : Controller
////    {
////        private readonly FastFoodDbContext _context;

////        public DashboardController(FastFoodDbContext context)
////        {
////            _context = context;
////        }

////        public IActionResult Index()
////        {
////            // ===== DỮ LIỆU THẬT =====
////            ViewBag.TotalRevenue = _context.Orders
////                                           .Where(o => o.Status == "Completed")
////                                           .Sum(o => o.TotalAmount);

////            ViewBag.TotalOrders = _context.Orders.Count();

////            ViewBag.TotalUsers = _context.Users.Count();

////            // Top món bán chạy
////            ViewBag.TopFoods = _context.OrderDetails
////                .GroupBy(x => x.Food.FoodName)
////                .Select(g => new
////                {
////                    FoodName = g.Key,
////                    Total = g.Sum(x => x.Quantity * x.Price)
////                })
////                .OrderByDescending(x => x.Total)
////                .Take(4)
////                .ToList();

////            return View();
////        }
////    }
////}
//using Microsoft.AspNetCore.Mvc;
//using web_fastfood_Snakoo.Data;

//namespace web_fastfood_Snakoo.Areas.Admin.Controllers
//{
//    [Area("Admin")]
//    public class DashboardController : Controller
//    {
//        private readonly FastFoodDbContext _context;

//        public DashboardController(FastFoodDbContext context)
//        {
//            _context = context;
//        }

//        public IActionResult Index()
//        {
//            // ===== ROW 1 : THỐNG KÊ TỔNG =====
//            ViewBag.TotalRevenue = _context.Orders
//                .Where(o => o.Status == "Completed")
//                .Sum(o => o.TotalAmount);

//            ViewBag.TotalOrders = _context.Orders.Count();

//            ViewBag.TotalUsers = _context.Users.Count();

//            // Top món bán chạy
//            ViewBag.TopFoods = _context.OrderDetails
//                .GroupBy(x => x.Food.FoodName)
//                .Select(g => new
//                {
//                    FoodName = g.Key,
//                    Total = g.Sum(x => x.Quantity * x.Price)
//                })
//                .OrderByDescending(x => x.Total)
//                .Take(4)
//                .ToList();

//            // ===== ROW 2 : DOANH THU THÁNG HIỆN TẠI =====
//            var now = DateTime.Now;

//            ViewBag.MonthRevenue = _context.Orders
//                .Where(o => o.Status == "Completed"
//                    && o.OrderDate.Month == now.Month
//                    && o.OrderDate.Year == now.Year)
//                .Sum(o => o.TotalAmount);

//            return View();
//        }
//    }
//}
//using Microsoft.AspNetCore.Mvc;
//using web_fastfood_Snakoo.Data;

//namespace web_fastfood_Snakoo.Areas.Admin.Controllers
//{
//    [Area("Admin")]
//    public class DashboardController : Controller
//    {
//        private readonly FastFoodDbContext _context;

//        public DashboardController(FastFoodDbContext context)
//        {
//            _context = context;
//        }

//        public IActionResult Index()
//        {
//            // ===== CARD DATA =====
//            ViewBag.TotalRevenue = _context.Orders
//                .Where(o => o.Status == "Completed")
//                .Sum(o => o.TotalAmount);

//            ViewBag.TotalOrders = _context.Orders.Count();
//            ViewBag.TotalUsers = _context.Users.Count();

//            // ===== DOANH THU THEO NĂM =====
//            var revenueByYear = _context.Orders
//                .Where(o => o.Status == "Completed")
//                .GroupBy(o => o.OrderDate.Year)
//                .Select(g => new
//                {
//                    Year = g.Key,
//                    Total = g.Sum(x => x.TotalAmount)
//                })
//                .OrderBy(x => x.Year)
//                .ToList();

//            ViewBag.YearLabels = revenueByYear.Select(x => x.Year).ToList();
//            ViewBag.YearRevenue = revenueByYear.Select(x => x.Total).ToList();


//            // ===== DOANH THU THEO THÁNG (CHO CHART) =====
//            var revenueByMonth = _context.Orders
//                .Where(o => o.Status == "Completed")
//                .GroupBy(o => o.OrderDate.Month)
//                .Select(g => new
//                {
//                    Month = g.Key,
//                    Total = g.Sum(x => x.TotalAmount)
//                })
//                .ToList();

//            // 12 tháng
//            decimal[] monthlyRevenue = new decimal[12];
//            foreach (var item in revenueByMonth)
//            {
//                monthlyRevenue[item.Month - 1] = item.Total;
//            }

//            ViewBag.MonthlyRevenue = monthlyRevenue;

//            // ===== TOP FOOD =====
//            ViewBag.TopFoods = _context.OrderDetails
//                .GroupBy(x => x.Food.FoodName)
//                .Select(g => new
//                {
//                    FoodName = g.Key,
//                    Total = g.Sum(x => x.Quantity * x.Price)
//                })
//                .OrderByDescending(x => x.Total)
//                .Take(5)
//                .ToList();

//            return View();
//        }
//    }
//}
using Microsoft.AspNetCore.Mvc;
using web_fastfood_Snakoo.Data;

namespace web_fastfood_Snakoo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly FastFoodDbContext _context;

        public DashboardController(FastFoodDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // ===== CARD DATA =====
            ViewBag.TotalRevenue = _context.Orders
                .Where(o => o.Status == "Completed")
                .Sum(o => o.TotalAmount);

            ViewBag.TotalOrders = _context.Orders.Count();
            ViewBag.TotalUsers = _context.Users.Count();

            // ===== DOANH THU THEO NĂM =====
            var revenueByYear = _context.Orders
                .Where(o => o.Status == "Completed")
                .GroupBy(o => o.OrderDate.Year)
                .Select(g => new
                {
                    Year = g.Key,
                    Total = g.Sum(x => x.TotalAmount)
                })
                .OrderBy(x => x.Year)
                .ToList();

            ViewBag.YearLabels = revenueByYear.Select(x => x.Year).ToList();
            ViewBag.YearRevenue = revenueByYear.Select(x => x.Total).ToList();

            // ===== DOANH THU THEO THÁNG =====
            var revenueByMonth = _context.Orders
                .Where(o => o.Status == "Completed")
                .GroupBy(o => o.OrderDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Total = g.Sum(x => x.TotalAmount)
                })
                .ToList();

            decimal[] monthlyRevenue = new decimal[12];
            foreach (var item in revenueByMonth)
            {
                monthlyRevenue[item.Month - 1] = item.Total;
            }
            ViewBag.MonthlyRevenue = monthlyRevenue;

            // ===== TOP FOOD (FIX LỖI SKIP) =====
            var topFoods = _context.OrderDetails
                .GroupBy(x => x.Food.FoodName)
                .Select(g => new
                {
                    FoodName = g.Key,
                    Total = g.Sum(x => x.Quantity * x.Price)
                })
                .OrderByDescending(x => x.Total)
                .Take(5)
                .ToList();

            ViewBag.TopFoodMain = topFoods.FirstOrDefault(); // TOP 1
            ViewBag.TopFoodList = topFoods.Skip(1).ToList(); // TOP còn lại

            return View();
        }
    }
}
