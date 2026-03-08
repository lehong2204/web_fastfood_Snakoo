////using Microsoft.AspNetCore.Mvc;

////namespace web_fastfood_Snakoo.Controllers
////{
////    public class OrderController : Controller
////    {
////        public IActionResult Index()
////        {
////            return View();
////        }
////    }
////}
////using Microsoft.AspNetCore.Mvc;
////using Newtonsoft.Json;
////using web_fastfood_Snakoo.Models;

////public class OrderController : Controller
////{
////    public IActionResult Checkout()
////    {
////        var session = HttpContext.Session.GetString("CART");

////        if (string.IsNullOrEmpty(session))
////            return RedirectToAction("Index", "Cart");

////        var cart = JsonConvert.DeserializeObject<List<CartItemVM>>(session);

////        return View(cart);
////    }
////}
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Newtonsoft.Json;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using web_fastfood_Snakoo.Models;
//using web_fastfood_Snakoo.Data;   // QUAN TRỌNG

//namespace web_fastfood_Snakoo.Controllers
//{
//    public class OrderController : Controller
//    {
//        private readonly FastFoodDbContext _context;

//        public OrderController(FastFoodDbContext context)
//        {
//            _context = context;
//        }

//        // ===== CHECKOUT =====
//        public IActionResult Checkout()
//        {
//            var session = HttpContext.Session.GetString("CART");

//            if (string.IsNullOrEmpty(session))
//                return RedirectToAction("Index", "Cart");

//            var cart = JsonConvert.DeserializeObject<List<CartItemVM>>(session);

//            return View(cart);
//        }

//        // ===== PLACE ORDER =====
//        [HttpPost]
//        public IActionResult PlaceOrder(
//        string FullName,
//        string Phone,
//        string Email,
//        string Province,
//        string District,
//        string Ward,
//        string DetailAddress,
//        string PaymentMethod)
//        {
//            var errors = new Dictionary<string, string>();

//            if (string.IsNullOrWhiteSpace(FullName))
//                errors.Add("FullName", "Vui lòng nhập họ tên");

//            if (string.IsNullOrWhiteSpace(Phone))
//            {
//                errors.Add("Phone", "Vui lòng nhập số điện thoại");
//            }
//            else if (!System.Text.RegularExpressions.Regex.IsMatch(Phone, @"^0\d{9}$"))
//            {
//                errors.Add("Phone", "Số điện thoại không hợp lệ (10 số, bắt đầu bằng 0)");
//            }

//            if (string.IsNullOrWhiteSpace(Email))
//                errors.Add("Email", "Vui lòng nhập email");

//            if (string.IsNullOrWhiteSpace(Province))
//                errors.Add("Province", "Vui lòng chọn tỉnh/thành phố");

//            if (string.IsNullOrWhiteSpace(District))
//                errors.Add("District", "Vui lòng chọn quận/huyện");

//            if (string.IsNullOrWhiteSpace(Ward))
//                errors.Add("Ward", "Vui lòng chọn phường/xã");

//            if (string.IsNullOrWhiteSpace(DetailAddress))
//                errors.Add("DetailAddress", "Vui lòng nhập địa chỉ cụ thể");

//            if (string.IsNullOrWhiteSpace(PaymentMethod))
//                errors.Add("PaymentMethod", "Vui lòng chọn phương thức thanh toán");

//            if (errors.Count > 0)
//                return Json(new { success = false, errors });

//            var session = HttpContext.Session.GetString("CART");

//            if (string.IsNullOrEmpty(session))
//                return Json(new { success = false });

//            var cart = JsonConvert.DeserializeObject<List<CartItemVM>>(session);

//            if (cart == null || cart.Count == 0)
//                return Json(new { success = false });

//            var order = new Order
//            {
//                UserId = 1,
//                OrderDate = DateTime.Now,
//                Status = "Chờ xác nhận",
//                TotalAmount = cart.Sum(x => x.Price * x.Quantity)
//            };

//            _context.Orders.Add(order);
//            _context.SaveChanges();

//            foreach (var item in cart)
//            {
//                _context.OrderDetails.Add(new OrderDetail
//                {
//                    OrderId = order.OrderId,
//                    FoodId = item.Id,
//                    Quantity = item.Quantity,
//                    Price = item.Price
//                });
//            }

//            _context.SaveChanges();
//            HttpContext.Session.Remove("CART");

//            return Json(new { success = true });
//        }
//    }
//}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using web_fastfood_Snakoo.Models;
using web_fastfood_Snakoo.Data;   // QUAN TRỌNG
using web_fastfood_Snakoo.Filters;  // ← thêm dòng này

namespace web_fastfood_Snakoo.Controllers
{
    public class OrderController : Controller
    {
        private readonly FastFoodDbContext _context;

        public OrderController(FastFoodDbContext context)
        {
            _context = context;
        }

        // ===== CHECKOUT =====
        //[RequireLogin]   // ← thêm dòng này
        //public IActionResult Checkout()
        //{
        //    var session = HttpContext.Session.GetString("CART");

        //    if (string.IsNullOrEmpty(session))
        //        return RedirectToAction("Index", "Cart");

        //    var cart = JsonConvert.DeserializeObject<List<CartItemVM>>(session);

        //    return View(cart);
        //}
        [RequireLogin]
        public IActionResult Checkout()
        {
            var session = HttpContext.Session.GetString("CART");
            if (string.IsNullOrEmpty(session))
                return RedirectToAction("Index", "Cart");

            var cart = JsonConvert.DeserializeObject<List<CartItemVM>>(session);

            // Lấy thông tin user từ Session để điền sẵn form
            ViewBag.FullName = HttpContext.Session.GetString("FullName") ?? "";
            ViewBag.Email = HttpContext.Session.GetString("Email") ?? "";
            ViewBag.Phone = HttpContext.Session.GetString("Phone") ?? "";  // ← Phải có dòng này

            // Nếu muốn lấy Phone từ DB (khuyến nghị nếu Phone quan trọng)
            // var userId = HttpContext.Session.GetInt32("UserId");
            // if (userId.HasValue)
            // {
            //     var user = _context.Users.Find(userId.Value);
            //     if (user != null)
            //     {
            //         ViewBag.Phone = user.Phone ?? "";
            //     }
            // }

            return View(cart);
        }

        // ===== PLACE ORDER =====
        //[RequireLogin]   // ← thêm dòng này
        //[HttpPost]
        //public IActionResult PlaceOrder(
        //string FullName,
        //string Phone,
        //string Email,
        //string Province,
        //string District,
        //string Ward,
        //string DetailAddress,
        //string PaymentMethod)
        //{
        //    var errors = new Dictionary<string, string>();

        //    if (string.IsNullOrWhiteSpace(FullName))
        //        errors.Add("FullName", "Vui lòng nhập họ tên");

        //    if (string.IsNullOrWhiteSpace(Phone))
        //    {
        //        errors.Add("Phone", "Vui lòng nhập số điện thoại");
        //    }
        //    else if (!System.Text.RegularExpressions.Regex.IsMatch(Phone, @"^0\d{9}$"))
        //    {
        //        errors.Add("Phone", "Số điện thoại không hợp lệ (10 số, bắt đầu bằng 0)");
        //    }

        //    if (string.IsNullOrWhiteSpace(Email))
        //        errors.Add("Email", "Vui lòng nhập email");

        //    if (string.IsNullOrWhiteSpace(Province))
        //        errors.Add("Province", "Vui lòng chọn tỉnh/thành phố");

        //    if (string.IsNullOrWhiteSpace(District))
        //        errors.Add("District", "Vui lòng chọn quận/huyện");

        //    if (string.IsNullOrWhiteSpace(Ward))
        //        errors.Add("Ward", "Vui lòng chọn phường/xã");

        //    if (string.IsNullOrWhiteSpace(DetailAddress))
        //        errors.Add("DetailAddress", "Vui lòng nhập địa chỉ cụ thể");

        //    if (string.IsNullOrWhiteSpace(PaymentMethod))
        //        errors.Add("PaymentMethod", "Vui lòng chọn phương thức thanh toán");

        //    if (errors.Count > 0)
        //        return Json(new { success = false, errors });

        //    var session = HttpContext.Session.GetString("CART");

        //    if (string.IsNullOrEmpty(session))
        //        return Json(new { success = false });

        //    var cart = JsonConvert.DeserializeObject<List<CartItemVM>>(session);

        //    if (cart == null || cart.Count == 0)
        //        return Json(new { success = false });

        //    var order = new Order
        //    {
        //        UserId = 1,
        //        OrderDate = DateTime.Now,
        //        Status = "Chờ xác nhận",
        //        TotalAmount = cart.Sum(x => x.Price * x.Quantity)
        //    };

        //    _context.Orders.Add(order);
        //    _context.SaveChanges();

        //    foreach (var item in cart)
        //    {
        //        _context.OrderDetails.Add(new OrderDetail
        //        {
        //            OrderId = order.OrderId,
        //            FoodId = item.Id,
        //            Quantity = item.Quantity,
        //            Price = item.Price
        //        });
        //    }

        //    _context.SaveChanges();
        //    HttpContext.Session.Remove("CART");

        //    return Json(new { success = true });
        //}
        [RequireLogin]
        [HttpPost]
        public IActionResult PlaceOrder(
    string FullName,
    string Phone,
    string Email,
    string Province,
    string District,
    string Ward,
    string DetailAddress,
    string PaymentMethod)
        {
            var errors = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(FullName))
                errors.Add("FullName", "Vui lòng nhập họ tên");
            if (string.IsNullOrWhiteSpace(Phone))
            {
                errors.Add("Phone", "Vui lòng nhập số điện thoại");
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(Phone, @"^0\d{9}$"))
            {
                errors.Add("Phone", "Số điện thoại không hợp lệ (10 số, bắt đầu bằng 0)");
            }
            if (string.IsNullOrWhiteSpace(Email))
                errors.Add("Email", "Vui lòng nhập email");
            if (string.IsNullOrWhiteSpace(Province))
                errors.Add("Province", "Vui lòng chọn tỉnh/thành phố");
            if (string.IsNullOrWhiteSpace(District))
                errors.Add("District", "Vui lòng chọn quận/huyện");
            if (string.IsNullOrWhiteSpace(Ward))
                errors.Add("Ward", "Vui lòng chọn phường/xã");
            if (string.IsNullOrWhiteSpace(DetailAddress))
                errors.Add("DetailAddress", "Vui lòng nhập địa chỉ cụ thể");
            if (string.IsNullOrWhiteSpace(PaymentMethod))
                errors.Add("PaymentMethod", "Vui lòng chọn phương thức thanh toán");

            if (errors.Count > 0)
                return Json(new { success = false, errors });

            var session = HttpContext.Session.GetString("CART");
            if (string.IsNullOrEmpty(session))
                return Json(new { success = false });

            var cart = JsonConvert.DeserializeObject<List<CartItemVM>>(session);
            if (cart == null || cart.Count == 0)
                return Json(new { success = false });

            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId <= 0)
                return Json(new { success = false, message = "Vui lòng đăng nhập để đặt hàng" });

            var order = new Order
            {
                UserId = userId.Value,
                OrderDate = DateTime.Now,
                Status = "Chờ xác nhận",
                TotalAmount = cart.Sum(x => x.Price * x.Quantity)
            };

            _context.Orders.Add(order);
            _context.SaveChanges();  // Lưu order trước để có OrderId

            foreach (var item in cart)
            {
                _context.OrderDetails.Add(new OrderDetail
                {
                    OrderId = order.OrderId,
                    FoodId = item.Type == "Food" ? item.Id : (int?)null,  // ← Đúng kiểu nullable
                                                                          // ComboId = item.Type == "Combo" ? item.Id : (int?)null, // Nếu có Combo
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }

            _context.SaveChanges();
            HttpContext.Session.Remove("CART");

            return Json(new { success = true, orderId = order.OrderId });
        }

        // ===== GET MY ORDERS =====
        //[RequireLogin]   // ← thêm dòng này
        //public IActionResult GetMyOrders()
        //{
        //    // ==========================================================
        //    // TODO:
        //    // Hiện tại đang fix cứng UserId = 1 để test.
        //    // Sau này khi làm chức năng đăng nhập:
        //    //  - Lấy UserId từ Session hoặc Identity
        //    //  - Nếu chưa đăng nhập thì return Json({ success = false })
        //    //  - Chỉ cho user đã login xem đơn hàng của chính họ
        //    // ==========================================================

        //    var orders = _context.Orders
        //        .Where(o => o.UserId == 1)
        //        .OrderByDescending(o => o.OrderDate)
        //        .Select(o => new
        //        {
        //            orderId = o.OrderId,
        //            orderDate = o.OrderDate.ToString("dd/MM/yyyy HH:mm"),
        //            status = o.Status,
        //            totalAmount = o.TotalAmount
        //        })
        //        .ToList();

        //    return Json(new { success = true, orders });
        //}
        // XÓA [RequireLogin] ở đây
        public IActionResult GetMyOrders()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            // Nếu chưa đăng nhập → trả JSON lỗi (không redirect)
            if (userId == null || userId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Vui lòng đăng nhập để xem đơn hàng"
                });
            }

            var orders = _context.Orders
                .Where(o => o.UserId == userId.Value)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    orderId = o.OrderId,
                    orderDate = o.OrderDate.ToString("dd/MM/yyyy HH:mm"),
                    status = o.Status,
                    totalAmount = o.TotalAmount
                })
                .ToList();

            return Json(new { success = true, orders });
        }
        [HttpGet]
        public IActionResult GetOrderDetails(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null || userId <= 0)
                return Json(new { success = false });

            var order = _context.Orders
                .Where(o => o.OrderId == id && o.UserId == userId.Value)
                .Select(o => new
                {
                    orderId = o.OrderId,
                    orderDate = o.OrderDate.ToString("dd/MM/yyyy HH:mm"),
                    status = o.Status,
                    totalAmount = o.TotalAmount,
                    items = o.OrderDetails.Select(d => new
                    {
                        name = d.FoodId != null
                                ? d.Food.FoodName
                                : d.Combo.ComboName,
                        quantity = d.Quantity,
                        price = d.Price
                    }).ToList()
                })
                .FirstOrDefault();

            if (order == null)
                return Json(new { success = false });

            return Json(new { success = true, order });
        }
    }
}