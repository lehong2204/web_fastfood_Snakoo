//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Newtonsoft.Json;
//using web_fastfood_Snakoo.Data;          // DbContext nằm ở đây
//using web_fastfood_Snakoo.Models;        // Model


//namespace web_fastfood_Snakoo.Controllers
//{
//    public class CartController : Controller
//    {
//        private readonly FastFoodDbContext _context;

//        public CartController(FastFoodDbContext context)
//        {
//            _context = context;
//        }

//        // ================== HIỂN THỊ GIỎ ==================
//        public IActionResult Index()
//        {
//            var cart = GetCart();
//            return View(cart);
//        }

//        // ================== ADD FOOD ==================
//        public IActionResult AddFood(int id, int quantity = 1)
//        {
//            var food = _context.Foods
//                               .AsNoTracking()
//                               .FirstOrDefault(f => f.FoodId == id);

//            if (food == null) return NotFound();

//            var cart = GetCart();

//            var existing = cart.FirstOrDefault(x => x.Id == id && x.Type == "Food");

//            if (existing != null)
//            {
//                existing.Quantity += quantity;   // 🔥 sửa chỗ này
//            }
//            else
//            {
//                cart.Add(new CartItemVM
//                {
//                    Id = food.FoodId,
//                    Name = food.FoodName,
//                    Image = food.Image,
//                    Price = food.Price,
//                    Quantity = quantity,         // 🔥 sửa chỗ này
//                    Type = "Food"
//                });
//            }

//            SaveCart(cart);
//            return Ok();   // 🔥 đổi từ RedirectToAction thành Ok()
//        }

//        // ================== ADD COMBO ==================
//        public IActionResult AddCombo(int id, int quantity = 1)
//        {
//            var combo = _context.Combos
//                                .AsNoTracking()
//                                .FirstOrDefault(c => c.ComboId == id);

//            if (combo == null) return NotFound();

//            var cart = GetCart();

//            var existing = cart.FirstOrDefault(x => x.Id == id && x.Type == "Combo");

//            if (existing != null)
//            {
//                existing.Quantity += quantity;
//            }
//            else
//            {
//                cart.Add(new CartItemVM
//                {
//                    Id = combo.ComboId,
//                    Name = combo.ComboName,
//                    Image = combo.Image,
//                    Price = combo.Price,
//                    Quantity = quantity,
//                    Type = "Combo"
//                });
//            }

//            SaveCart(cart);
//            return Ok();
//        }

//        // ================== XÓA ITEM ==================
//        public IActionResult Remove(int id, string type)
//        {
//            var cart = GetCart();

//            var item = cart.FirstOrDefault(x => x.Id == id && x.Type == type);

//            if (item != null)
//                cart.Remove(item);

//            SaveCart(cart);
//            return RedirectToAction("Index");
//        }

//        // ================== LẤY GIỎ TỪ SESSION ==================
//        private List<CartItemVM> GetCart()
//        {
//            var session = HttpContext.Session.GetString("CART");

//            if (!string.IsNullOrEmpty(session))
//                return JsonConvert.DeserializeObject<List<CartItemVM>>(session);

//            return new List<CartItemVM>();
//        }
//        // ================== UPDATE QUANTITY ==================
//        [HttpPost]
//        public IActionResult UpdateQuantity(int id, string type, int quantity)
//        {
//            var cart = GetCart();

//            var item = cart.FirstOrDefault(x => x.Id == id && x.Type == type);

//            if (item != null)
//            {
//                if (quantity < 1)
//                    quantity = 1;

//                item.Quantity = quantity;
//            }

//            SaveCart(cart);

//            return RedirectToAction("Index");
//        }

//        // ================== LƯU GIỎ ==================
//        private void SaveCart(List<CartItemVM> cart)
//        {
//            HttpContext.Session.SetString("CART",
//                JsonConvert.SerializeObject(cart));
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using web_fastfood_Snakoo.Data;
using web_fastfood_Snakoo.Models;
using web_fastfood_Snakoo.Filters;  // ← thêm dòng này

namespace web_fastfood_Snakoo.Controllers
{
    public class CartController : Controller
    {
        private readonly FastFoodDbContext _context;

        public CartController(FastFoodDbContext context)
        {
            _context = context;
        }

        // ================== HIỂN THỊ GIỎ ==================
        [RequireLogin]   // ← thêm dòng này
        public IActionResult Index()
        {
            return View(GetCart());
        }

        // ================== ADD FOOD ==================
        [RequireLogin]   // ← thêm dòng này
        public IActionResult AddFood(int id, int quantity = 1)
        {
            var food = _context.Foods
                               .AsNoTracking()
                               .FirstOrDefault(f => f.FoodId == id);

            if (food == null) return NotFound();

            var cart = GetCart();

            var existing = cart.FirstOrDefault(x => x.Id == id && x.Type == "Food");

            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItemVM
                {
                    Id = food.FoodId,
                    Name = food.FoodName,
                    Image = food.Image,
                    Price = food.Price,
                    Quantity = quantity < 1 ? 1 : quantity,
                    Type = "Food"
                });
            }

            SaveCart(cart);
            return Ok();
        }

        // ================== ADD COMBO ==================
        [RequireLogin]   // ← thêm dòng này
        public IActionResult AddCombo(int id, int quantity = 1)
        {
            var combo = _context.Combos
                                .AsNoTracking()
                                .FirstOrDefault(c => c.ComboId == id);

            if (combo == null) return NotFound();

            var cart = GetCart();

            var existing = cart.FirstOrDefault(x => x.Id == id && x.Type == "Combo");

            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItemVM
                {
                    Id = combo.ComboId,
                    Name = combo.ComboName,
                    Image = combo.Image,
                    Price = combo.Price,
                    Quantity = quantity < 1 ? 1 : quantity,
                    Type = "Combo"
                });
            }

            SaveCart(cart);
            return Ok();
        }

        // ================== UPDATE QUANTITY ==================
        [RequireLogin]   // ← thêm dòng này
        [HttpPost]
        public IActionResult UpdateQuantity(int id, string type, int quantity)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.Id == id && x.Type == type);

            if (item == null)
                return RedirectToAction("Index");

            if (quantity <= 0)
            {
                cart.Remove(item); // nếu giảm về 0 thì xoá luôn
            }
            else
            {
                item.Quantity = quantity;
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        // ================== REMOVE ==================
        [RequireLogin]   // ← thêm dòng này
        public IActionResult Remove(int id, string type)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.Id == id && x.Type == type);

            if (item != null)
                cart.Remove(item);

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        // ================== LẤY GIỎ ==================
        private List<CartItemVM> GetCart()
        {
            var session = HttpContext.Session.GetString("CART");

            if (string.IsNullOrEmpty(session))  
                return new List<CartItemVM>();

            return JsonConvert.DeserializeObject<List<CartItemVM>>(session)
                   ?? new List<CartItemVM>();
        }

        // ================== LƯU GIỎ ==================
        private void SaveCart(List<CartItemVM> cart)
        {
            HttpContext.Session.SetString("CART",
                JsonConvert.SerializeObject(cart));
        }
    }
}