////using System;
////using System.Collections.Generic;
////using System.Linq;
////using System.Threading.Tasks;
////using Microsoft.AspNetCore.Mvc;
////using Microsoft.AspNetCore.Mvc.Rendering;
////using Microsoft.EntityFrameworkCore;
////using web_fastfood_Snakoo.Data;
////using web_fastfood_Snakoo.Models;

////namespace web_fastfood_Snakoo.Areas.Admin.Controllers
////{
////    [Area("Admin")]
////    public class FoodsController : Controller
////    {
////        private readonly FastFoodDbContext _context;

////        public FoodsController(FastFoodDbContext context)
////        {
////            _context = context;
////        }

////        // GET: Admin/Foods
////        // GET: Admin/Foods
////        public async Task<IActionResult> Index(string? search, int? categoryId)
////        {
////            ViewBag.Search = search;
////            ViewBag.CategoryId = categoryId;

////            // Truyền danh mục cho dropdown lọc
////            ViewBag.Categories = await _context.Categories
////                                               .OrderBy(c => c.CategoryName)
////                                               .ToListAsync();

////            var query = _context.Foods.Include(f => f.Category).AsQueryable();

////            if (!string.IsNullOrWhiteSpace(search))
////                query = query.Where(f => f.FoodName.Contains(search));

////            if (categoryId.HasValue)
////                query = query.Where(f => f.CategoryId == categoryId.Value);

////            return View(await query.ToListAsync());
////        }

////        // GET: Admin/Foods/Details/5
////        public async Task<IActionResult> Details(int? id)
////        {
////            if (id == null)
////            {
////                return NotFound();
////            }

////            var food = await _context.Foods
////                .Include(f => f.Category)
////                .FirstOrDefaultAsync(m => m.FoodId == id);
////            if (food == null)
////            {
////                return NotFound();
////            }

////            return View(food);
////        }

////        // GET: Admin/Foods/Create
////        public IActionResult Create()
////        {
////            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryId");
////            return View();
////        }

////        // POST: Admin/Foods/Create
////        // To protect from overposting attacks, enable the specific properties you want to bind to.
////        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
////        [HttpPost]
////        [ValidateAntiForgeryToken]
////        public async Task<IActionResult> Create([Bind("FoodId,FoodName,Price,Description,Image,CategoryId,AverageRating,ReviewCount,IsActive")] Food food)
////        {
////            if (ModelState.IsValid)
////            {
////                _context.Add(food);
////                await _context.SaveChangesAsync();
////                return RedirectToAction(nameof(Index));
////            }
////            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryId", food.CategoryId);
////            return View(food);
////        }

////        // GET: Admin/Foods/Edit/5
////        public async Task<IActionResult> Edit(int? id)
////        {
////            if (id == null)
////            {
////                return NotFound();
////            }

////            var food = await _context.Foods
////                .Include(f => f.FoodImages)
////                .Include(f => f.Category)  // Load Category để chắc chắn (nếu cần hiển thị tên)
////                .FirstOrDefaultAsync(f => f.FoodId == id);

////            if (food == null)
////            {
////                return NotFound();
////            }

////            // Load danh sách danh mục cho dropdown
////            var categories = await _context.Categories
////                .OrderBy(c => c.CategoryName)
////                .ToListAsync();

////            // Sử dụng SelectList và đặt tên ViewBag rõ ràng
////            ViewBag.CategoriesList = new SelectList(categories, "CategoryId", "CategoryName", food.CategoryId);

////            // Debug (xóa sau khi fix xong nếu muốn)
////            ViewBag.DebugCategoryCount = categories.Count;

////            return View(food);
////        }

////        // POST: Admin/Foods/Edit/5
////        [HttpPost]
////        [ValidateAntiForgeryToken]
////        public async Task<IActionResult> Edit(int id, Food food,
////            IFormFile mainImage,
////            List<IFormFile> additionalImages)
////        {
////            if (id != food.FoodId)
////            {
////                return NotFound();
////            }

////            // Bỏ validation cho các trường không bind trực tiếp từ form
////            ModelState.Remove("Image");
////            ModelState.Remove("Category");
////            ModelState.Remove("FoodImages");
////            ModelState.Remove("AverageRating");
////            ModelState.Remove("ReviewCount");

////            if (ModelState.IsValid)
////            {
////                try
////                {
////                    var existingFood = await _context.Foods
////                        .Include(f => f.FoodImages)
////                        .FirstOrDefaultAsync(f => f.FoodId == id);

////                    if (existingFood == null)
////                    {
////                        return NotFound();
////                    }

////                    // Cập nhật thông tin cơ bản
////                    existingFood.FoodName = food.FoodName;
////                    existingFood.Description = food.Description;
////                    existingFood.Price = food.Price;
////                    existingFood.CategoryId = food.CategoryId;
////                    existingFood.IsActive = food.IsActive;

////                    // Xử lý ảnh chính (nếu upload mới thì thay thế)
////                    if (mainImage != null && mainImage.Length > 0)
////                    {
////                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(mainImage.FileName);
////                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/foods", fileName);

////                        using (var stream = new FileStream(filePath, FileMode.Create))
////                        {
////                            await mainImage.CopyToAsync(stream);
////                        }

////                        existingFood.Image = fileName;
////                    }

////                    // Xử lý ảnh phụ (thêm mới, không xóa cũ)
////                    if (additionalImages != null && additionalImages.Any())
////                    {
////                        foreach (var file in additionalImages.Where(f => f != null && f.Length > 0))
////                        {
////                            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
////                            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/foods", fileName);

////                            using (var stream = new FileStream(filePath, FileMode.Create))
////                            {
////                                await file.CopyToAsync(stream);
////                            }

////                            existingFood.FoodImages.Add(new FoodImage
////                            {
////                                ImageUrl = fileName
////                            });
////                        }
////                    }

////                    _context.Update(existingFood);
////                    await _context.SaveChangesAsync();

////                    return RedirectToAction(nameof(Index));
////                }
////                catch (DbUpdateConcurrencyException)
////                {
////                    if (!FoodExists(food.FoodId))
////                    {
////                        return NotFound();
////                    }
////                    else
////                    {
////                        throw;
////                    }
////                }
////            }

////            // Nếu ModelState không valid → load lại danh mục để dropdown không trống
////            var categoriesError = await _context.Categories
////                .OrderBy(c => c.CategoryName)
////                .ToListAsync();

////            ViewBag.CategoriesList = new SelectList(categoriesError, "CategoryId", "CategoryName", food.CategoryId);

////            // Load lại ảnh phụ để hiển thị
////            food.FoodImages = await _context.FoodImages
////                .Where(fi => fi.FoodId == id)
////                .ToListAsync();

////            // Debug cho POST error case
////            ViewBag.DebugCategoryCount = categoriesError.Count;

////            return View(food);
////        }
////        // GET: Admin/Foods/Delete/5
////        public async Task<IActionResult> Delete(int? id)
////        {
////            if (id == null)
////            {
////                return NotFound();
////            }

////            var food = await _context.Foods
////                .Include(f => f.Category)
////                .FirstOrDefaultAsync(m => m.FoodId == id);
////            if (food == null)
////            {
////                return NotFound();
////            }

////            return View(food);
////        }

////        // POST: Admin/Foods/Delete/5
////        [HttpPost, ActionName("Delete")]
////        [ValidateAntiForgeryToken]
////        public async Task<IActionResult> DeleteConfirmed(int id)
////        {
////            var food = await _context.Foods.FindAsync(id);
////            if (food != null)
////            {
////                _context.Foods.Remove(food);
////            }

////            await _context.SaveChangesAsync();
////            return RedirectToAction(nameof(Index));
////        }
////        // TOGGLE ACTIVE
////        [HttpPost]
////        [ValidateAntiForgeryToken]
////        public async Task<IActionResult> ToggleActive(int id)
////        {
////            var food = await _context.Foods.FindAsync(id);
////            if (food == null) return NotFound();

////            food.IsActive = !food.IsActive;
////            await _context.SaveChangesAsync();
////            return Ok();
////        }

////        // DELETE AJAX
////        [HttpPost]
////        [ValidateAntiForgeryToken]
////        public async Task<IActionResult> DeleteAjax(int id)
////        {
////            var food = await _context.Foods.FindAsync(id);
////            if (food == null)
////                return Json(new { success = false, message = "Không tìm thấy món" });

////            _context.Foods.Remove(food);
////            await _context.SaveChangesAsync();

////            return Json(new { success = true });
////        }
////        private bool FoodExists(int id)
////        {
////            return _context.Foods.Any(e => e.FoodId == id);
////        }
////    }
////}
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using web_fastfood_Snakoo.Data;
//using web_fastfood_Snakoo.Models;

//namespace web_fastfood_Snakoo.Areas.Admin.Controllers
//{
//    [Area("Admin")]
//    public class FoodsController : Controller
//    {
//        private readonly FastFoodDbContext _context;
//        private readonly IWebHostEnvironment _env;

//        public FoodsController(FastFoodDbContext context, IWebHostEnvironment env)
//        {
//            _context = context;
//            _env = env;
//        }

//        // ─────────────────────────────────────────────────────────
//        // INDEX
//        // ─────────────────────────────────────────────────────────
//        public async Task<IActionResult> Index(string? search, int? categoryId, string? isActive)
//        {
//            ViewBag.Search = search;
//            ViewBag.CategoryId = categoryId;
//            ViewBag.IsActive = isActive;

//            ViewBag.Categories = await _context.Categories
//                                               .OrderBy(c => c.CategoryName)
//                                               .ToListAsync();

//            var query = _context.Foods
//                .Include(f => f.Category)
//                .Include(f => f.FoodPriceHistories)
//                .AsQueryable();

//            if (!string.IsNullOrWhiteSpace(search))
//                query = query.Where(f => f.FoodName.Contains(search));

//            if (categoryId.HasValue)
//                query = query.Where(f => f.CategoryId == categoryId.Value);

//            if (!string.IsNullOrWhiteSpace(isActive))
//            {
//                bool active = isActive == "true";
//                query = query.Where(f => f.IsActive == active);
//            }

//            return View(await query.ToListAsync());
//        }

//        // ─────────────────────────────────────────────────────────
//        // DETAILS
//        // ─────────────────────────────────────────────────────────
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null) return NotFound();

//            var food = await _context.Foods
//                .Include(f => f.Category)
//                .Include(f => f.FoodImages)
//                .Include(f => f.FoodPriceHistories)
//                .FirstOrDefaultAsync(m => m.FoodId == id);

//            if (food == null) return NotFound();

//            return View(food);
//        }

//        // ─────────────────────────────────────────────────────────
//        // CREATE – GET
//        // ─────────────────────────────────────────────────────────
//        public IActionResult Create()
//        {
//            LoadCategoryList();
//            return View();
//        }

//        // ─────────────────────────────────────────────────────────
//        // CREATE – POST
//        // ─────────────────────────────────────────────────────────
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(
//            Food food,
//            IFormFile? mainImage,
//            List<IFormFile>? additionalImages,
//            decimal? OldPrice)
//        {
//            ModelState.Remove("Image");
//            ModelState.Remove("Category");
//            ModelState.Remove("FoodImages");
//            ModelState.Remove("FoodReviews");
//            ModelState.Remove("FoodPriceHistories");
//            ModelState.Remove("AverageRating");
//            ModelState.Remove("ReviewCount");

//            if (ModelState.IsValid)
//            {
//                // Lưu ảnh chính
//                if (mainImage != null && mainImage.Length > 0)
//                    food.Image = await SaveImageAsync(mainImage);

//                _context.Foods.Add(food);
//                await _context.SaveChangesAsync();

//                // Lịch sử giá (nếu có giá gốc)
//                if (OldPrice.HasValue && OldPrice.Value > 0)
//                {
//                    _context.FoodPriceHistories.Add(new FoodPriceHistory
//                    {
//                        FoodId = food.FoodId,
//                        OldPrice = OldPrice.Value,
//                        NewPrice = food.Price,
//                        ChangedAt = DateTime.Now,
//                        Note = "Giá khởi tạo"
//                    });
//                }

//                // Ảnh phụ
//                await SaveAdditionalImagesAsync(food.FoodId, additionalImages);

//                await _context.SaveChangesAsync();

//                TempData["Success"] = $"Đã thêm món \"{food.FoodName}\" thành công!";
//                return RedirectToAction(nameof(Index));
//            }

//            LoadCategoryList(food.CategoryId);
//            return View(food);
//        }

//        // ─────────────────────────────────────────────────────────
//        // EDIT – GET
//        // ─────────────────────────────────────────────────────────
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return NotFound();

//            var food = await _context.Foods
//                .Include(f => f.FoodImages)
//                .Include(f => f.FoodPriceHistories)
//                .FirstOrDefaultAsync(f => f.FoodId == id);

//            if (food == null) return NotFound();

//            LoadCategoryList(food.CategoryId);
//            return View(food);
//        }

//        // ─────────────────────────────────────────────────────────
//        // EDIT – POST
//        // ─────────────────────────────────────────────────────────
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(
//            int id,
//            Food food,
//            IFormFile? mainImage,
//            List<IFormFile>? additionalImages,
//            decimal? OldPrice)
//        {
//            if (id != food.FoodId) return NotFound();

//            ModelState.Remove("Image");
//            ModelState.Remove("Category");
//            ModelState.Remove("FoodImages");
//            ModelState.Remove("FoodReviews");
//            ModelState.Remove("FoodPriceHistories");
//            ModelState.Remove("AverageRating");
//            ModelState.Remove("ReviewCount");

//            if (ModelState.IsValid)
//            {
//                var existing = await _context.Foods
//                    .Include(f => f.FoodImages)
//                    .Include(f => f.FoodPriceHistories)
//                    .FirstOrDefaultAsync(f => f.FoodId == id);

//                if (existing == null) return NotFound();

//                // Kiểm tra thay đổi giá → lưu lịch sử
//                if (existing.Price != food.Price)
//                {
//                    _context.FoodPriceHistories.Add(new FoodPriceHistory
//                    {
//                        FoodId = id,
//                        OldPrice = OldPrice ?? existing.Price,
//                        NewPrice = food.Price,
//                        ChangedAt = DateTime.Now,
//                        Note = "Cập nhật giá"
//                    });
//                }

//                // Cập nhật thông tin cơ bản
//                existing.FoodName = food.FoodName;
//                existing.Description = food.Description;
//                existing.Price = food.Price;
//                existing.CategoryId = food.CategoryId;
//                existing.IsActive = food.IsActive;

//                // Ảnh chính mới
//                if (mainImage != null && mainImage.Length > 0)
//                    existing.Image = await SaveImageAsync(mainImage);

//                // Ảnh phụ mới
//                await SaveAdditionalImagesAsync(id, additionalImages);

//                await _context.SaveChangesAsync();

//                TempData["Success"] = $"Đã cập nhật món \"{existing.FoodName}\"!";
//                return RedirectToAction(nameof(Index));
//            }

//            LoadCategoryList(food.CategoryId);
//            food.FoodImages = await _context.FoodImages.Where(fi => fi.FoodId == id).ToListAsync();
//            food.FoodPriceHistories = await _context.FoodPriceHistories.Where(h => h.FoodId == id).ToListAsync();
//            return View(food);
//        }

//        // ─────────────────────────────────────────────────────────
//        // DELETE – GET
//        // ─────────────────────────────────────────────────────────
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null) return NotFound();

//            var food = await _context.Foods
//                .Include(f => f.Category)
//                .Include(f => f.FoodImages)
//                .Include(f => f.FoodPriceHistories)
//                .FirstOrDefaultAsync(m => m.FoodId == id);

//            if (food == null) return NotFound();

//            return View(food);
//        }

//        // ─────────────────────────────────────────────────────────
//        // DELETE – POST
//        // ─────────────────────────────────────────────────────────
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var food = await _context.Foods
//                .Include(f => f.FoodImages)
//                .FirstOrDefaultAsync(f => f.FoodId == id);

//            if (food != null)
//            {
//                // Xóa file ảnh vật lý
//                DeleteImageFile(food.Image);
//                foreach (var img in food.FoodImages)
//                    DeleteImageFile(img.ImageUrl);

//                _context.Foods.Remove(food);
//                await _context.SaveChangesAsync();
//                TempData["Success"] = $"Đã xóa món \"{food.FoodName}\"!";
//            }

//            return RedirectToAction(nameof(Index));
//        }

//        // ─────────────────────────────────────────────────────────
//        // AJAX: TOGGLE ACTIVE
//        // ─────────────────────────────────────────────────────────
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> ToggleActive(int id)
//        {
//            var food = await _context.Foods.FindAsync(id);
//            if (food == null) return NotFound();

//            food.IsActive = !food.IsActive;
//            await _context.SaveChangesAsync();
//            return Ok();
//        }

//        // ─────────────────────────────────────────────────────────
//        // AJAX: DELETE
//        // ─────────────────────────────────────────────────────────
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteAjax(int id)
//        {
//            var food = await _context.Foods
//                .Include(f => f.FoodImages)
//                .FirstOrDefaultAsync(f => f.FoodId == id);

//            if (food == null)
//                return Json(new { success = false, message = "Không tìm thấy món ăn!" });

//            DeleteImageFile(food.Image);
//            foreach (var img in food.FoodImages)
//                DeleteImageFile(img.ImageUrl);

//            _context.Foods.Remove(food);
//            await _context.SaveChangesAsync();

//            return Json(new { success = true });
//        }

//        // ─────────────────────────────────────────────────────────
//        // AJAX: XÓA ẢNH PHỤ ĐƠN LẺ
//        // ─────────────────────────────────────────────────────────
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteImage(int id)
//        {
//            var img = await _context.FoodImages.FindAsync(id);
//            if (img == null)
//                return Json(new { success = false, message = "Không tìm thấy ảnh!" });

//            DeleteImageFile(img.ImageUrl);
//            _context.FoodImages.Remove(img);
//            await _context.SaveChangesAsync();

//            return Json(new { success = true });
//        }

//        // ─────────────────────────────────────────────────────────
//        // HELPER: Lưu ảnh vào wwwroot/images/foods/
//        // ─────────────────────────────────────────────────────────
//        private async Task<string> SaveImageAsync(IFormFile file)
//        {
//            var folder = Path.Combine(_env.WebRootPath, "images", "foods");
//            Directory.CreateDirectory(folder);

//            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
//            var filePath = Path.Combine(folder, fileName);

//            using var stream = new FileStream(filePath, FileMode.Create);
//            await file.CopyToAsync(stream);

//            return fileName;
//        }

//        // ─────────────────────────────────────────────────────────
//        // HELPER: Lưu nhiều ảnh phụ
//        // ─────────────────────────────────────────────────────────
//        private async Task SaveAdditionalImagesAsync(int foodId, List<IFormFile>? files)
//        {
//            if (files == null || !files.Any()) return;

//            foreach (var file in files.Where(f => f != null && f.Length > 0))
//            {
//                var fileName = await SaveImageAsync(file);
//                _context.FoodImages.Add(new FoodImage
//                {
//                    FoodId = foodId,
//                    ImageUrl = fileName
//                });
//            }
//        }

//        // ─────────────────────────────────────────────────────────
//        // HELPER: Xóa file ảnh vật lý
//        // ─────────────────────────────────────────────────────────
//        private void DeleteImageFile(string? fileName)
//        {
//            if (string.IsNullOrEmpty(fileName)) return;
//            var path = Path.Combine(_env.WebRootPath, "images", "foods", fileName);
//            if (System.IO.File.Exists(path))
//                System.IO.File.Delete(path);
//        }

//        // ─────────────────────────────────────────────────────────
//        // HELPER: Load danh mục cho ViewBag
//        // ─────────────────────────────────────────────────────────
//        private void LoadCategoryList(int? selectedId = null)
//        {
//            var cats = _context.Categories.OrderBy(c => c.CategoryName).ToList();
//            ViewBag.CategoriesList = new SelectList(cats, "CategoryId", "CategoryName", selectedId);
//        }

//        private bool FoodExists(int id) =>
//            _context.Foods.Any(e => e.FoodId == id);
//    }
//}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using web_fastfood_Snakoo.Data;
using web_fastfood_Snakoo.Models;

namespace web_fastfood_Snakoo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class FoodsController : Controller
    {
        private readonly FastFoodDbContext _context;
        private readonly IWebHostEnvironment _env;

        public FoodsController(FastFoodDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ── INDEX ──────────────────────────────────────────────
        public async Task<IActionResult> Index(string? search, int? categoryId, string? isActive)
        {
            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;
            ViewBag.IsActive = isActive;

            ViewBag.Categories = await _context.Categories
                                               .OrderBy(c => c.CategoryName)
                                               .ToListAsync();

            var query = _context.Foods
                .Include(f => f.Category)
                .Include(f => f.FoodPriceHistories)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(f => f.FoodName.Contains(search));

            if (categoryId.HasValue)
                query = query.Where(f => f.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(isActive))
            {
                bool active = isActive == "true";
                query = query.Where(f => f.IsActive == active);
            }

            return View(await query.ToListAsync());
        }

        // ── DETAILS ────────────────────────────────────────────
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var food = await _context.Foods
                .Include(f => f.Category)
                .Include(f => f.FoodImages)
                .Include(f => f.FoodPriceHistories)
                .FirstOrDefaultAsync(m => m.FoodId == id);

            if (food == null) return NotFound();
            return View(food);
        }

        // ── CREATE GET ─────────────────────────────────────────
        public IActionResult Create()
        {
            LoadCategoryList();
            return View();
        }

        // ── CREATE POST ────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("FoodName,Price,Description,CategoryId,IsActive")] Food food,
            IFormFile? mainImage,
            List<IFormFile>? additionalImages,
            decimal? OldPrice)
        {
            // Xóa validation các field không có trong form
            foreach (var key in new[] {
                "Image","Category","FoodImages","FoodReviews",
                "FoodPriceHistories","AverageRating","ReviewCount","FoodId"
            })
                ModelState.Remove(key);

            if (!ModelState.IsValid)
            {
                LoadCategoryList(food.CategoryId);
                return View(food);
            }

            food.AverageRating = 0;
            food.ReviewCount = 0;

            if (mainImage != null && mainImage.Length > 0)
                food.Image = await SaveImageAsync(mainImage);

            _context.Foods.Add(food);
            await _context.SaveChangesAsync();

            if (OldPrice.HasValue && OldPrice.Value > 0)
            {
                _context.FoodPriceHistories.Add(new FoodPriceHistory
                {
                    FoodId = food.FoodId,
                    OldPrice = OldPrice.Value,
                    NewPrice = food.Price,
                    ChangedAt = DateTime.Now,
                    Note = "Giá khởi tạo"
                });
            }

            await SaveAdditionalImagesAsync(food.FoodId, additionalImages);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã thêm món \"{food.FoodName}\" thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ── EDIT GET ───────────────────────────────────────────
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var food = await _context.Foods
                .Include(f => f.FoodImages)
                .Include(f => f.FoodPriceHistories)
                .FirstOrDefaultAsync(f => f.FoodId == id);

            if (food == null) return NotFound();

            LoadCategoryList(food.CategoryId);
            return View(food);
        }

        // ── EDIT POST ──────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("FoodId,FoodName,Price,Description,CategoryId,IsActive")] Food food,
            IFormFile? mainImage,
            List<IFormFile>? additionalImages,
            decimal? OldPrice)
        {
            if (id != food.FoodId) return NotFound();

            foreach (var key in new[] {
                "Image","Category","FoodImages","FoodReviews",
                "FoodPriceHistories","AverageRating","ReviewCount"
            })
                ModelState.Remove(key);

            if (!ModelState.IsValid)
            {
                LoadCategoryList(food.CategoryId);
                food.FoodImages = await _context.FoodImages.Where(fi => fi.FoodId == id).ToListAsync();
                food.FoodPriceHistories = await _context.FoodPriceHistories.Where(h => h.FoodId == id).ToListAsync();
                return View(food);
            }

            var existing = await _context.Foods
                .Include(f => f.FoodImages)
                .Include(f => f.FoodPriceHistories)
                .FirstOrDefaultAsync(f => f.FoodId == id);

            if (existing == null) return NotFound();

            if (existing.Price != food.Price)
            {
                _context.FoodPriceHistories.Add(new FoodPriceHistory
                {
                    FoodId = id,
                    OldPrice = OldPrice ?? existing.Price,
                    NewPrice = food.Price,
                    ChangedAt = DateTime.Now,
                    Note = "Cập nhật giá"
                });
            }

            existing.FoodName = food.FoodName;
            existing.Description = food.Description;
            existing.Price = food.Price;
            existing.CategoryId = food.CategoryId;
            existing.IsActive = food.IsActive;

            if (mainImage != null && mainImage.Length > 0)
                existing.Image = await SaveImageAsync(mainImage);

            await SaveAdditionalImagesAsync(id, additionalImages);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã cập nhật món \"{existing.FoodName}\"!";
            return RedirectToAction(nameof(Index));
        }

        // ── DELETE GET ─────────────────────────────────────────
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var food = await _context.Foods
                .Include(f => f.Category)
                .Include(f => f.FoodImages)
                .Include(f => f.FoodPriceHistories)
                .FirstOrDefaultAsync(m => m.FoodId == id);

            if (food == null) return NotFound();
            return View(food);
        }

        // ── DELETE POST ────────────────────────────────────────
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var food = await _context.Foods
                .Include(f => f.FoodImages)
                .FirstOrDefaultAsync(f => f.FoodId == id);

            if (food != null)
            {
                DeleteImageFile(food.Image);
                foreach (var img in food.FoodImages)
                    DeleteImageFile(img.ImageUrl);

                _context.Foods.Remove(food);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa món \"{food.FoodName}\"!";
            }

            return RedirectToAction(nameof(Index));
        }

        // ── AJAX TOGGLE ACTIVE ─────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var food = await _context.Foods.FindAsync(id);
            if (food == null) return NotFound();
            food.IsActive = !food.IsActive;
            await _context.SaveChangesAsync();
            return Ok();
        }

        // ── AJAX DELETE ────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAjax(int id)
        {
            var food = await _context.Foods
                .Include(f => f.FoodImages)
                .FirstOrDefaultAsync(f => f.FoodId == id);

            if (food == null)
                return Json(new { success = false, message = "Không tìm thấy món ăn!" });

            DeleteImageFile(food.Image);
            foreach (var img in food.FoodImages)
                DeleteImageFile(img.ImageUrl);

            _context.Foods.Remove(food);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        // ── AJAX XÓA ẢNH PHỤ ──────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteImage(int id)
        {
            var img = await _context.FoodImages.FindAsync(id);
            if (img == null)
                return Json(new { success = false, message = "Không tìm thấy ảnh!" });

            DeleteImageFile(img.ImageUrl);
            _context.FoodImages.Remove(img);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        // ── HELPERS ────────────────────────────────────────────
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "images", "foods");
            Directory.CreateDirectory(folder);
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var path = Path.Combine(folder, fileName);
            await using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return fileName;
        }

        private async Task SaveAdditionalImagesAsync(int foodId, List<IFormFile>? files)
        {
            if (files == null) return;
            foreach (var file in files.Where(f => f != null && f.Length > 0))
            {
                var fileName = await SaveImageAsync(file);
                _context.FoodImages.Add(new FoodImage { FoodId = foodId, ImageUrl = fileName });
            }
        }

        private void DeleteImageFile(string? fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return;
            var path = Path.Combine(_env.WebRootPath, "images", "foods", fileName);
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
        }

        private void LoadCategoryList(int? selectedId = null)
        {
            var cats = _context.Categories.OrderBy(c => c.CategoryName).ToList();
            ViewBag.CategoriesList = new SelectList(cats, "CategoryId", "CategoryName", selectedId);
        }
    }
}