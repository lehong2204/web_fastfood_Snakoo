//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using web_fastfood_Snakoo.Data;
//using web_fastfood_Snakoo.Models;

//namespace web_fastfood_Snakoo.Areas.Admin.Controllers
//{
//    [Area("Admin")]
//    public class OrdersController : Controller
//    {
//        private readonly FastFoodDbContext _context;

//        public OrdersController(FastFoodDbContext context)
//        {
//            _context = context;
//        }

//        // GET: Admin/Orders
//        public async Task<IActionResult> Index()
//        {
//            var fastFoodDbContext = _context.Orders.Include(o => o.User);
//            return View(await fastFoodDbContext.ToListAsync());
//        }

//        // GET: Admin/Orders/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var order = await _context.Orders
//                .Include(o => o.User)
//                .FirstOrDefaultAsync(m => m.OrderId == id);
//            if (order == null)
//            {
//                return NotFound();
//            }

//            return View(order);
//        }

//        // GET: Admin/Orders/Create
//        public IActionResult Create()
//        {
//            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId");
//            return View();
//        }

//        // POST: Admin/Orders/Create
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("OrderId,UserId,OrderDate,TotalAmount,Status")] Order order)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(order);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", order.UserId);
//            return View(order);
//        }

//        // GET: Admin/Orders/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var order = await _context.Orders.FindAsync(id);
//            if (order == null)
//            {
//                return NotFound();
//            }
//            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", order.UserId);
//            return View(order);
//        }

//        // POST: Admin/Orders/Edit/5
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("OrderId,UserId,OrderDate,TotalAmount,Status")] Order order)
//        {
//            if (id != order.OrderId)
//            {
//                return NotFound();
//            }

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(order);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!OrderExists(order.OrderId))
//                    {
//                        return NotFound();
//                    }
//                    else
//                    {
//                        throw;
//                    }
//                }
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", order.UserId);
//            return View(order);
//        }

//        // GET: Admin/Orders/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var order = await _context.Orders
//                .Include(o => o.User)
//                .FirstOrDefaultAsync(m => m.OrderId == id);
//            if (order == null)
//            {
//                return NotFound();
//            }

//            return View(order);
//        }

//        // POST: Admin/Orders/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var order = await _context.Orders.FindAsync(id);
//            if (order != null)
//            {
//                _context.Orders.Remove(order);
//            }

//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        private bool OrderExists(int id)
//        {
//            return _context.Orders.Any(e => e.OrderId == id);
//        }
//    }
//}
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using web_fastfood_Snakoo.Data;
//using web_fastfood_Snakoo.Models;

//namespace web_fastfood_Snakoo.Areas.Admin.Controllers
//{
//    [Area("Admin")]
//    public class OrdersController : Controller
//    {
//        private readonly FastFoodDbContext _context;

//        public OrdersController(FastFoodDbContext context)
//        {
//            _context = context;
//        }

//        // GET: Admin/Orders
//        public async Task<IActionResult> Index(string? status)
//        {
//            ViewBag.Status = status ?? "";

//            var query = _context.Orders
//                                .Include(o => o.User)
//                                .Include(o => o.OrderDetails)
//                                .AsQueryable();

//            if (!string.IsNullOrWhiteSpace(status))
//                query = query.Where(o => o.Status == status);

//            return View(await query.OrderByDescending(o => o.OrderDate).ToListAsync());
//        }

//        // GET: Admin/Orders/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null) return NotFound();

//            var order = await _context.Orders
//                .Include(o => o.User)
//                .Include(o => o.OrderDetails)
//                    .ThenInclude(d => d.Food)
//                .Include(o => o.OrderDetails)
//                    .ThenInclude(d => d.Combo)
//                .FirstOrDefaultAsync(m => m.OrderId == id);

//            if (order == null) return NotFound();
//            return View(order);
//        }

//        // GET: Admin/Orders/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return NotFound();

//            var order = await _context.Orders
//                                      .Include(o => o.User)
//                                      .FirstOrDefaultAsync(o => o.OrderId == id);
//            if (order == null) return NotFound();

//            return View(order);
//        }

//        // POST: Admin/Orders/Edit/5 — chỉ cập nhật Status
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id,
//            [Bind("OrderId,UserId,OrderDate,TotalAmount,Status")] Order order)
//        {
//            if (id != order.OrderId) return NotFound();

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(order);
//                    await _context.SaveChangesAsync();
//                    TempData["Success"] = $"Đã cập nhật trạng thái đơn #{id}!";
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!_context.Orders.Any(e => e.OrderId == id)) return NotFound();
//                    throw;
//                }
//                return RedirectToAction(nameof(Index));
//            }

//            var fullOrder = await _context.Orders.Include(o => o.User)
//                                                 .FirstOrDefaultAsync(o => o.OrderId == id);
//            return View(fullOrder ?? order);
//        }
//    }
//}
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using web_fastfood_Snakoo.Data;
//using web_fastfood_Snakoo.Models;

//namespace web_fastfood_Snakoo.Areas.Admin.Controllers
//{
//    [Area("Admin")]
//    public class OrdersController : Controller
//    {
//        private readonly FastFoodDbContext _context;

//        public OrdersController(FastFoodDbContext context)
//        {
//            _context = context;
//        }

//        // ── INDEX ──────────────────────────────────────────────
//        public async Task<IActionResult> Index(
//            string? status,
//            string? search,
//            string? dateRange,
//            int page = 1)
//        {
//            const int PageSize = 20;

//            ViewBag.Status = status ?? "";
//            ViewBag.Search = search ?? "";
//            ViewBag.DateRange = dateRange ?? "";
//            ViewBag.Page = page;

//            var query = _context.Orders
//                .Include(o => o.User)
//                .Include(o => o.OrderDetails)
//                .AsQueryable();

//            // Lọc trạng thái
//            if (!string.IsNullOrWhiteSpace(status))
//                query = query.Where(o => o.Status == status);

//            // Tìm kiếm theo tên / email khách
//            if (!string.IsNullOrWhiteSpace(search))
//                query = query.Where(o =>
//                    o.User != null &&
//                    (o.User.FullName.Contains(search) || o.User.Email.Contains(search)));

//            // Lọc khoảng ngày
//            var today = DateTime.Today;
//            if (dateRange == "today")
//                query = query.Where(o => o.OrderDate.Date == today);
//            else if (dateRange == "5days")
//                query = query.Where(o => o.OrderDate.Date >= today.AddDays(-5));
//            else if (dateRange == "10days")
//                query = query.Where(o => o.OrderDate.Date >= today.AddDays(-10));
//            else if (dateRange == "30days")
//                query = query.Where(o => o.OrderDate.Date >= today.AddDays(-30));

//            var totalCount = await query.CountAsync();
//            ViewBag.TotalCount = totalCount;
//            ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);

//            var orders = await query
//                .OrderByDescending(o => o.OrderDate)
//                .Skip((page - 1) * PageSize)
//                .Take(PageSize)
//                .ToListAsync();

//            return View(orders);
//        }

//        // ── DETAILS ────────────────────────────────────────────
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null) return NotFound();

//            var order = await _context.Orders
//                .Include(o => o.User)
//                .Include(o => o.OrderDetails)
//                    .ThenInclude(d => d.Food)
//                .Include(o => o.OrderDetails)
//                    .ThenInclude(d => d.Combo)
//                .FirstOrDefaultAsync(m => m.OrderId == id);

//            if (order == null) return NotFound();
//            return View(order);
//        }

//        // ── EDIT GET ───────────────────────────────────────────
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return NotFound();

//            var order = await _context.Orders
//                .Include(o => o.User)
//                .FirstOrDefaultAsync(o => o.OrderId == id);

//            if (order == null) return NotFound();
//            return View(order);
//        }

//        // ── EDIT POST ──────────────────────────────────────────
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id,
//            [Bind("OrderId,UserId,OrderDate,TotalAmount,Status")] Order order)
//        {
//            if (id != order.OrderId) return NotFound();

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(order);
//                    await _context.SaveChangesAsync();
//                    TempData["Success"] = $"Đã cập nhật trạng thái đơn #{id}!";
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!_context.Orders.Any(e => e.OrderId == id)) return NotFound();
//                    throw;
//                }
//                return RedirectToAction(nameof(Index));
//            }

//            var fullOrder = await _context.Orders.Include(o => o.User)
//                                                 .FirstOrDefaultAsync(o => o.OrderId == id);
//            return View(fullOrder ?? order);
//        }
//    }
//}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using web_fastfood_Snakoo.Data;
using web_fastfood_Snakoo.Models;

namespace web_fastfood_Snakoo.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/orders")]
    public class OrdersController : Controller
    {
        private readonly FastFoodDbContext _context;

        public OrdersController(FastFoodDbContext context)
        {
            _context = context;
        }

        // ── INDEX ──────────────────────────────────────────────
        [HttpGet("")]
        public async Task<IActionResult> Index(
            string? status,
            string? search,
            string? dateRange,
            int page = 1)
        {
            const int PageSize = 20;
            ViewBag.Status = status ?? "";
            ViewBag.Search = search ?? "";
            ViewBag.DateRange = dateRange ?? "";
            ViewBag.Page = page;

            var query = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(o => o.Status == status);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(o =>
                    o.User != null &&
                    (o.User.FullName.Contains(search) || o.User.Email.Contains(search)));

            var today = DateTime.Today;
            if (dateRange == "today")
                query = query.Where(o => o.OrderDate.Date == today);
            else if (dateRange == "5days")
                query = query.Where(o => o.OrderDate.Date >= today.AddDays(-5));
            else if (dateRange == "10days")
                query = query.Where(o => o.OrderDate.Date >= today.AddDays(-10));
            else if (dateRange == "30days")
                query = query.Where(o => o.OrderDate.Date >= today.AddDays(-30));

            var totalCount = await query.CountAsync();
            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);

            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            return View(orders);
        }

        // ── DETAILS ────────────────────────────────────────────
        [HttpGet("details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(d => d.Food)
                .Include(o => o.OrderDetails)
                    .ThenInclude(d => d.Combo)
                .FirstOrDefaultAsync(m => m.OrderId == id);

            if (order == null) return NotFound();
            return View(order);
        }

        // ── EDIT GET ───────────────────────────────────────────
        [HttpGet("edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return NotFound();
            return View(order);
        }

        // ── EDIT POST ──────────────────────────────────────────
        //[HttpPost("edit/{id}")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id,
        //    [Bind("OrderId,UserId,OrderDate,TotalAmount,Status")] Order order)
        //{
        //    if (id != order.OrderId) return NotFound();

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _context.Update(order);
        //            await _context.SaveChangesAsync();
        //            TempData["Success"] = $"Da cap nhat trang thai don #{id}!";
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!_context.Orders.Any(e => e.OrderId == id)) return NotFound();
        //            throw;
        //        }
        //        return RedirectToAction("Index");
        //    }

        //    var fullOrder = await _context.Orders.Include(o => o.User)
        //                                         .FirstOrDefaultAsync(o => o.OrderId == id);
        //    return View(fullOrder ?? order);
        //}
        // ── EDIT POST ──────────────────────────────────────────
        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string Status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            try
            {
                order.Status = Status;   // ✅ Chỉ cập nhật trạng thái
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Đã cập nhật trạng thái đơn #{id}!";
            }
            catch (Exception)
            {
                TempData["Error"] = "Cập nhật thất bại!";
            }

            return RedirectToAction("Index");
        }
    }
}
