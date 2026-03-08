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
//    public class ComboesController : Controller
//    {
//        private readonly FastFoodDbContext _context;

//        public ComboesController(FastFoodDbContext context)
//        {
//            _context = context;
//        }

//        // GET: Admin/Comboes
//        public async Task<IActionResult> Index()
//        {
//            return View(await _context.Combos.ToListAsync());
//        }

//        // GET: Admin/Comboes/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var combo = await _context.Combos
//                .FirstOrDefaultAsync(m => m.ComboId == id);
//            if (combo == null)
//            {
//                return NotFound();
//            }

//            return View(combo);
//        }

//        // GET: Admin/Comboes/Create
//        public IActionResult Create()
//        {
//            return View();
//        }

//        // POST: Admin/Comboes/Create
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("ComboId,ComboName,Price,Description,Image,AverageRating,ReviewCount,IsActive")] Combo combo)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(combo);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            return View(combo);
//        }

//        // GET: Admin/Comboes/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var combo = await _context.Combos.FindAsync(id);
//            if (combo == null)
//            {
//                return NotFound();
//            }
//            return View(combo);
//        }

//        // POST: Admin/Comboes/Edit/5
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("ComboId,ComboName,Price,Description,Image,AverageRating,ReviewCount,IsActive")] Combo combo)
//        {
//            if (id != combo.ComboId)
//            {
//                return NotFound();
//            }

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(combo);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!ComboExists(combo.ComboId))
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
//            return View(combo);
//        }

//        // GET: Admin/Comboes/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var combo = await _context.Combos
//                .FirstOrDefaultAsync(m => m.ComboId == id);
//            if (combo == null)
//            {
//                return NotFound();
//            }

//            return View(combo);
//        }

//        // POST: Admin/Comboes/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var combo = await _context.Combos.FindAsync(id);
//            if (combo != null)
//            {
//                _context.Combos.Remove(combo);
//            }

//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        private bool ComboExists(int id)
//        {
//            return _context.Combos.Any(e => e.ComboId == id);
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
//    public class ComboesController : Controller
//    {
//        private readonly FastFoodDbContext _context;

//        public ComboesController(FastFoodDbContext context)
//        {
//            _context = context;
//        }

//        // GET: Admin/Comboes
//        public async Task<IActionResult> Index(string? search)
//        {
//            ViewBag.Search = search;

//            var query = _context.Combos.AsQueryable();

//            if (!string.IsNullOrWhiteSpace(search))
//                query = query.Where(c => c.ComboName.Contains(search));

//            return View(await query.ToListAsync());
//        }

//        // GET: Admin/Comboes/Create
//        public IActionResult Create()
//        {
//            return View();
//        }

//        // POST: Admin/Comboes/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(
//            [Bind("ComboId,ComboName,Price,Description,Image,IsActive")] Combo combo)
//        {
//            if (ModelState.IsValid)
//            {
//                combo.AverageRating = 0;
//                combo.ReviewCount = 0;
//                _context.Add(combo);
//                await _context.SaveChangesAsync();
//                TempData["Success"] = "Thêm combo thành công!";
//                return RedirectToAction(nameof(Index));
//            }
//            return View(combo);
//        }

//        // GET: Admin/Comboes/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return NotFound();
//            var combo = await _context.Combos.FindAsync(id);
//            if (combo == null) return NotFound();
//            return View(combo);
//        }

//        // POST: Admin/Comboes/Edit/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id,
//            [Bind("ComboId,ComboName,Price,Description,Image,AverageRating,ReviewCount,IsActive")] Combo combo)
//        {
//            if (id != combo.ComboId) return NotFound();

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(combo);
//                    await _context.SaveChangesAsync();
//                    TempData["Success"] = "Cập nhật combo thành công!";
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!_context.Combos.Any(e => e.ComboId == id)) return NotFound();
//                    throw;
//                }
//                return RedirectToAction(nameof(Index));
//            }
//            return View(combo);
//        }

//        // POST: Admin/Comboes/ToggleActive/5  (AJAX)
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> ToggleActive(int id)
//        {
//            var combo = await _context.Combos.FindAsync(id);
//            if (combo == null) return NotFound();

//            combo.IsActive = !combo.IsActive;
//            await _context.SaveChangesAsync();
//            return Ok(new { isActive = combo.IsActive });
//        }

//        // POST: Admin/Comboes/DeleteAjax/5  (AJAX)
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteAjax(int id)
//        {
//            var combo = await _context.Combos.FindAsync(id);
//            if (combo == null)
//                return Json(new { success = false, message = "Không tìm thấy combo" });

//            _context.Combos.Remove(combo);
//            await _context.SaveChangesAsync();
//            return Json(new { success = true });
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
    public class ComboesController : Controller
    {
        private readonly FastFoodDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ComboesController(FastFoodDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ── INDEX ──────────────────────────────────────────────
        public async Task<IActionResult> Index(string? search, string? isActive)
        {
            ViewBag.Search = search;
            ViewBag.IsActive = isActive;

            var query = _context.Combos
                .Include(c => c.ComboPriceHistories)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(c => c.ComboName.Contains(search));

            if (!string.IsNullOrWhiteSpace(isActive))
            {
                bool active = isActive == "true";
                query = query.Where(c => c.IsActive == active);
            }

            return View(await query.ToListAsync());
        }

        // ── DETAILS ────────────────────────────────────────────
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var combo = await _context.Combos
                .Include(c => c.ComboPriceHistories)
                .Include(c => c.ComboDetails)
                    .ThenInclude(cd => cd.Food)
                .FirstOrDefaultAsync(m => m.ComboId == id);

            if (combo == null) return NotFound();
            return View(combo);
        }

        // ── CREATE GET ─────────────────────────────────────────
        public IActionResult Create()
        {
            return View();
        }

        // ── CREATE POST ────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ComboName,Price,Description,IsActive")] Combo combo,
            IFormFile? mainImage,
            decimal? OldPrice)
        {
            foreach (var key in new[] {
                "Image","ComboDetails","ComboReviews",
                "ComboPriceHistories","AverageRating","ReviewCount","ComboId"
            })
                ModelState.Remove(key);

            if (!ModelState.IsValid)
                return View(combo);

            combo.AverageRating = 0;
            combo.ReviewCount = 0;

            if (mainImage != null && mainImage.Length > 0)
                combo.Image = await SaveImageAsync(mainImage, "combos");

            _context.Combos.Add(combo);
            await _context.SaveChangesAsync();

            if (OldPrice.HasValue && OldPrice.Value > 0)
            {
                _context.ComboPriceHistories.Add(new ComboPriceHistory
                {
                    ComboId = combo.ComboId,
                    OldPrice = OldPrice.Value,
                    NewPrice = combo.Price,
                    ChangedAt = DateTime.Now,
                    Note = "Giá khởi tạo"
                });
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = $"Đã thêm combo \"{combo.ComboName}\" thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ── EDIT GET ───────────────────────────────────────────
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var combo = await _context.Combos
                .Include(c => c.ComboPriceHistories)
                .FirstOrDefaultAsync(c => c.ComboId == id);

            if (combo == null) return NotFound();
            return View(combo);
        }

        // ── EDIT POST ──────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("ComboId,ComboName,Price,Description,IsActive")] Combo combo,
            IFormFile? mainImage,
            decimal? OldPrice)
        {
            if (id != combo.ComboId) return NotFound();

            foreach (var key in new[] {
                "Image","ComboDetails","ComboReviews",
                "ComboPriceHistories","AverageRating","ReviewCount"
            })
                ModelState.Remove(key);

            if (!ModelState.IsValid)
            {
                combo.ComboPriceHistories = await _context.ComboPriceHistories
                    .Where(h => h.ComboId == id).ToListAsync();
                return View(combo);
            }

            var existing = await _context.Combos
                .Include(c => c.ComboPriceHistories)
                .FirstOrDefaultAsync(c => c.ComboId == id);

            if (existing == null) return NotFound();

            if (existing.Price != combo.Price)
            {
                _context.ComboPriceHistories.Add(new ComboPriceHistory
                {
                    ComboId = id,
                    OldPrice = OldPrice ?? existing.Price,
                    NewPrice = combo.Price,
                    ChangedAt = DateTime.Now,
                    Note = "Cập nhật giá"
                });
            }

            existing.ComboName = combo.ComboName;
            existing.Description = combo.Description;
            existing.Price = combo.Price;
            existing.IsActive = combo.IsActive;

            if (mainImage != null && mainImage.Length > 0)
                existing.Image = await SaveImageAsync(mainImage, "combos");

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã cập nhật combo \"{existing.ComboName}\"!";
            return RedirectToAction(nameof(Index));
        }

        // ── DELETE GET ─────────────────────────────────────────
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var combo = await _context.Combos
                .Include(c => c.ComboPriceHistories)
                .FirstOrDefaultAsync(m => m.ComboId == id);

            if (combo == null) return NotFound();
            return View(combo);
        }

        // ── DELETE POST ────────────────────────────────────────
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var combo = await _context.Combos.FindAsync(id);
            if (combo != null)
            {
                DeleteImageFile(combo.Image, "combos");
                _context.Combos.Remove(combo);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa combo \"{combo.ComboName}\"!";
            }
            return RedirectToAction(nameof(Index));
        }

        // ── AJAX TOGGLE ACTIVE ─────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var combo = await _context.Combos.FindAsync(id);
            if (combo == null) return NotFound();
            combo.IsActive = !combo.IsActive;
            await _context.SaveChangesAsync();
            return Ok();
        }

        // ── AJAX DELETE ────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAjax(int id)
        {
            var combo = await _context.Combos.FindAsync(id);
            if (combo == null)
                return Json(new { success = false, message = "Không tìm thấy combo!" });

            DeleteImageFile(combo.Image, "combos");
            _context.Combos.Remove(combo);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        // ── HELPERS ────────────────────────────────────────────
        private async Task<string> SaveImageAsync(IFormFile file, string subfolder)
        {
            var folder = Path.Combine(_env.WebRootPath, "images", subfolder);
            Directory.CreateDirectory(folder);
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var path = Path.Combine(folder, fileName);
            await using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return fileName;
        }

        private void DeleteImageFile(string? fileName, string subfolder)
        {
            if (string.IsNullOrEmpty(fileName)) return;
            var path = Path.Combine(_env.WebRootPath, "images", subfolder, fileName);
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
        }
    }
}