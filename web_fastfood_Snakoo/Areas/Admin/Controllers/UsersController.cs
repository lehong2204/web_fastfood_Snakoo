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
//    public class UsersController : Controller
//    {
//        private readonly FastFoodDbContext _context;

//        public UsersController(FastFoodDbContext context)
//        {
//            _context = context;
//        }

//        // GET: Admin/Users
//        public async Task<IActionResult> Index()
//        {
//            var fastFoodDbContext = _context.Users.Include(u => u.Role);
//            return View(await fastFoodDbContext.ToListAsync());
//        }

//        // GET: Admin/Users/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var user = await _context.Users
//                .Include(u => u.Role)
//                .FirstOrDefaultAsync(m => m.UserId == id);
//            if (user == null)
//            {
//                return NotFound();
//            }

//            return View(user);
//        }

//        // GET: Admin/Users/Create
//        public IActionResult Create()
//        {
//            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleId");
//            return View();
//        }

//        // POST: Admin/Users/Create
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("UserId,FullName,Email,PasswordHash,Phone,Address,Avatar,RoleId,CreatedAt,IsActive")] User user)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(user);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleId", user.RoleId);
//            return View(user);
//        }

//        // GET: Admin/Users/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var user = await _context.Users.FindAsync(id);
//            if (user == null)
//            {
//                return NotFound();
//            }
//            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleId", user.RoleId);
//            return View(user);
//        }

//        // POST: Admin/Users/Edit/5
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("UserId,FullName,Email,PasswordHash,Phone,Address,Avatar,RoleId,CreatedAt,IsActive")] User user)
//        {
//            if (id != user.UserId)
//            {
//                return NotFound();
//            }

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(user);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!UserExists(user.UserId))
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
//            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleId", user.RoleId);
//            return View(user);
//        }

//        // GET: Admin/Users/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var user = await _context.Users
//                .Include(u => u.Role)
//                .FirstOrDefaultAsync(m => m.UserId == id);
//            if (user == null)
//            {
//                return NotFound();
//            }

//            return View(user);
//        }

//        // POST: Admin/Users/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var user = await _context.Users.FindAsync(id);
//            if (user != null)
//            {
//                _context.Users.Remove(user);
//            }

//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        private bool UserExists(int id)
//        {
//            return _context.Users.Any(e => e.UserId == id);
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
//    public class UsersController : Controller
//    {
//        private readonly FastFoodDbContext _context;
//        private readonly IWebHostEnvironment _env;

//        public UsersController(FastFoodDbContext context, IWebHostEnvironment env)
//        {
//            _context = context;
//            _env = env;
//        }

//        // ================= INDEX =================
//        public async Task<IActionResult> Index()
//        {
//            return View(await _context.Users
//                                      .Include(u => u.Role)
//                                      .ToListAsync());
//        }

//        // ================= DETAILS =================
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null) return NotFound();

//            var user = await _context.Users
//                                     .Include(u => u.Role)
//                                     .FirstOrDefaultAsync(u => u.UserId == id);

//            if (user == null) return NotFound();
//            return View(user);
//        }

//        // ================= CREATE =================
//        public IActionResult Create()
//        {
//            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName");
//            return View();
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(
//            [Bind("FullName,Email,PasswordHash,Phone,Address,RoleId,IsActive")] User user,
//            IFormFile? avatarFile)
//        {
//            if (ModelState.IsValid)
//            {
//                // upload avatar
//                if (avatarFile != null && avatarFile.Length > 0)
//                {
//                    string folder = Path.Combine(_env.WebRootPath, "uploads/avatars");
//                    Directory.CreateDirectory(folder);

//                    string fileName = Guid.NewGuid() + Path.GetExtension(avatarFile.FileName);
//                    string path = Path.Combine(folder, fileName);

//                    using var stream = new FileStream(path, FileMode.Create);
//                    await avatarFile.CopyToAsync(stream);

//                    user.Avatar = fileName;
//                }

//                user.CreatedAt = DateTime.Now;

//                _context.Add(user);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }

//            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName", user.RoleId);
//            return View(user);
//        }

//        // ================= EDIT =================
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return NotFound();

//            var user = await _context.Users.FindAsync(id);
//            if (user == null) return NotFound();

//            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName", user.RoleId);
//            return View(user);
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(
//            int id,
//            [Bind("UserId,FullName,Email,PasswordHash,Phone,Address,RoleId,IsActive")] User user,
//            IFormFile? avatarFile)
//        {
//            if (id != user.UserId) return NotFound();

//            var oldUser = await _context.Users.AsNoTracking()
//                                             .FirstOrDefaultAsync(u => u.UserId == id);
//            if (oldUser == null) return NotFound();

//            user.CreatedAt = oldUser.CreatedAt;
//            user.Avatar = oldUser.Avatar;

//            if (avatarFile != null && avatarFile.Length > 0)
//            {
//                string folder = Path.Combine(_env.WebRootPath, "uploads/avatars");
//                Directory.CreateDirectory(folder);

//                string fileName = Guid.NewGuid() + Path.GetExtension(avatarFile.FileName);
//                string path = Path.Combine(folder, fileName);

//                using var stream = new FileStream(path, FileMode.Create);
//                await avatarFile.CopyToAsync(stream);

//                user.Avatar = fileName;
//            }

//            _context.Update(user);
//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        // ================= DELETE =================
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null) return NotFound();

//            var user = await _context.Users
//                                     .Include(u => u.Role)
//                                     .FirstOrDefaultAsync(u => u.UserId == id);

//            if (user == null) return NotFound();
//            return View(user);
//        }

//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var user = await _context.Users.FindAsync(id);
//            if (user != null)
//                _context.Users.Remove(user);

//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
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
//    [Route("admin/users")]
//    public class UsersController : Controller
//    {
//        private readonly FastFoodDbContext _context;
//        private readonly IWebHostEnvironment _env;

//        public UsersController(FastFoodDbContext context, IWebHostEnvironment env)
//        {
//            _context = context;
//            _env = env;
//        }

//        // ================= INDEX =================
//        [HttpGet("")]
//        public async Task<IActionResult> Index()
//        {
//            var users = await _context.Users
//                                      .Include(u => u.Role)
//                                      .ToListAsync();

//            ViewData["Title"] = "Quản lý tài khoản";
//            return View(users);
//        }

//        // ================= CREATE =================
//        [HttpGet("create")]
//        public IActionResult Create()
//        {
//            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName");
//            return View();
//        }

//        [HttpPost("create")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(
//            User user,
//            IFormFile? avatarFile)
//        {
//            if (ModelState.IsValid)
//            {
//                // Check email trùng
//                if (await _context.Users.AnyAsync(u => u.Email == user.Email))
//                {
//                    ModelState.AddModelError("Email", "Email đã tồn tại!");
//                    ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName");
//                    return View(user);
//                }

//                // Upload avatar
//                if (avatarFile != null && avatarFile.Length > 0)
//                {
//                    string folder = Path.Combine(_env.WebRootPath, "uploads/avatars");
//                    Directory.CreateDirectory(folder);

//                    string fileName = Guid.NewGuid() + Path.GetExtension(avatarFile.FileName);
//                    string path = Path.Combine(folder, fileName);

//                    using var stream = new FileStream(path, FileMode.Create);
//                    await avatarFile.CopyToAsync(stream);

//                    user.Avatar = fileName;
//                }

//                user.CreatedAt = DateTime.Now;
//                _context.Users.Add(user);
//                await _context.SaveChangesAsync();

//                TempData["Success"] = "Thêm tài khoản thành công!";
//                return RedirectToAction("Index");
//            }

//            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName", user.RoleId);
//            return View(user);
//        }

//        // ================= EDIT =================
//        [HttpGet("edit/{id}")]
//        public async Task<IActionResult> Edit(int id)
//        {
//            var user = await _context.Users.FindAsync(id);
//            if (user == null) return NotFound();

//            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName", user.RoleId);
//            return View(user);
//        }

//        [HttpPost("edit/{id}")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, User user, IFormFile? avatarFile)
//        {
//            if (id != user.UserId) return NotFound();

//            var oldUser = await _context.Users.AsNoTracking()
//                                             .FirstOrDefaultAsync(u => u.UserId == id);
//            if (oldUser == null) return NotFound();

//            // Giữ dữ liệu cũ
//            user.CreatedAt = oldUser.CreatedAt;
//            user.Avatar = oldUser.Avatar;

//            // Upload avatar mới
//            if (avatarFile != null && avatarFile.Length > 0)
//            {
//                string folder = Path.Combine(_env.WebRootPath, "uploads/avatars");
//                Directory.CreateDirectory(folder);

//                string fileName = Guid.NewGuid() + Path.GetExtension(avatarFile.FileName);
//                string path = Path.Combine(folder, fileName);

//                using var stream = new FileStream(path, FileMode.Create);
//                await avatarFile.CopyToAsync(stream);

//                user.Avatar = fileName;
//            }

//            _context.Update(user);
//            await _context.SaveChangesAsync();

//            TempData["Success"] = "Cập nhật tài khoản thành công!";
//            return RedirectToAction("Index");
//        }

//        // ================= DELETE (AJAX) =================
//        [HttpPost("delete/{id}")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Delete(int id)
//        {
//            try
//            {
//                var user = await _context.Users.FindAsync(id);
//                if (user == null)
//                    return Json(new { success = false, message = "Không tìm thấy tài khoản!" });

//                _context.Users.Remove(user);
//                await _context.SaveChangesAsync();

//                return Json(new { success = true, message = "Xóa tài khoản thành công!" });
//            }
//            catch
//            {
//                return Json(new
//                {
//                    success = false,
//                    message = "Không thể xóa tài khoản (có dữ liệu liên quan)!"
//                });
//            }
//        }

//        // ================= TOGGLE ACTIVE (AJAX) =================
//        [HttpPost("toggle-active/{id}")]
//        public async Task<IActionResult> ToggleActive(int id)
//        {
//            try
//            {
//                var user = await _context.Users.FindAsync(id);
//                if (user == null)
//                    return Json(new { success = false });

//                user.IsActive = !user.IsActive;
//                await _context.SaveChangesAsync();

//                return Json(new { success = true });
//            }
//            catch
//            {
//                return Json(new { success = false });
//            }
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
//    [Route("admin/users")]
//    public class UsersController : Controller
//    {
//        private readonly FastFoodDbContext _context;
//        private readonly IWebHostEnvironment _env;

//        public UsersController(FastFoodDbContext context, IWebHostEnvironment env)
//        {
//            _context = context;
//            _env = env;
//        }

//        // ── INDEX (có search + filter vai trò) ──
//        [HttpGet("")]
//        public async Task<IActionResult> Index(string? search, string? roleFilter)
//        {
//            ViewBag.Search     = search;
//            ViewBag.RoleFilter = roleFilter ?? "";

//            var query = _context.Users.Include(u => u.Role).AsQueryable();

//            if (!string.IsNullOrWhiteSpace(search))
//                query = query.Where(u =>
//                    u.FullName.Contains(search) ||
//                    u.Email.Contains(search));

//            if (!string.IsNullOrWhiteSpace(roleFilter))
//                query = query.Where(u => u.Role != null && u.Role.RoleName == roleFilter);

//            return View(await query.ToListAsync());
//        }

//        // ── CREATE ──
//        [HttpGet("create")]
//        public IActionResult Create()
//        {
//            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName");
//            return View();
//        }

//        [HttpPost("create")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(User user, IFormFile? avatarFile)
//        {
//            if (ModelState.IsValid)
//            {
//                if (await _context.Users.AnyAsync(u => u.Email == user.Email))
//                {
//                    ModelState.AddModelError("Email", "Email đã tồn tại!");
//                    ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName");
//                    return View(user);
//                }

//                if (avatarFile != null && avatarFile.Length > 0)
//                    user.Avatar = await SaveAvatar(avatarFile);

//                user.CreatedAt = DateTime.Now;
//                _context.Users.Add(user);
//                await _context.SaveChangesAsync();

//                TempData["Success"] = "Thêm tài khoản thành công!";
//                return RedirectToAction("Index");
//            }

//            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName", user.RoleId);
//            return View(user);
//        }

//        // ── EDIT ──
//        [HttpGet("edit/{id}")]
//        public async Task<IActionResult> Edit(int id)
//        {
//            var user = await _context.Users.FindAsync(id);
//            if (user == null) return NotFound();

//            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName", user.RoleId);
//            return View(user);
//        }

//        [HttpPost("edit/{id}")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, User user, IFormFile? avatarFile)
//        {
//            if (id != user.UserId) return NotFound();

//            var oldUser = await _context.Users.AsNoTracking()
//                                             .FirstOrDefaultAsync(u => u.UserId == id);
//            if (oldUser == null) return NotFound();

//            user.CreatedAt = oldUser.CreatedAt;
//            user.Avatar    = oldUser.Avatar;

//            if (avatarFile != null && avatarFile.Length > 0)
//                user.Avatar = await SaveAvatar(avatarFile);

//            _context.Update(user);
//            await _context.SaveChangesAsync();

//            TempData["Success"] = "Cập nhật tài khoản thành công!";
//            return RedirectToAction("Index");
//        }

//        // ── DELETE (AJAX) ──
//        [HttpPost("delete/{id}")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Delete(int id)
//        {
//            try
//            {
//                var user = await _context.Users.FindAsync(id);
//                if (user == null)
//                    return Json(new { success = false, message = "Không tìm thấy tài khoản!" });

//                _context.Users.Remove(user);
//                await _context.SaveChangesAsync();
//                return Json(new { success = true });
//            }
//            catch
//            {
//                return Json(new { success = false, message = "Không thể xóa (có dữ liệu liên quan)!" });
//            }
//        }

//        // ── TOGGLE ACTIVE (AJAX) ──
//        [HttpPost("toggle-active/{id}")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> ToggleActive(int id)
//        {
//            var user = await _context.Users.FindAsync(id);
//            if (user == null) return Json(new { success = false });

//            user.IsActive = !user.IsActive;
//            await _context.SaveChangesAsync();
//            return Json(new { success = true, isActive = user.IsActive });
//        }

//        // ── HELPER upload avatar ──
//        private async Task<string> SaveAvatar(IFormFile file)
//        {
//            string folder   = Path.Combine(_env.WebRootPath, "uploads/avatars");
//            Directory.CreateDirectory(folder);
//            string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
//            string path     = Path.Combine(folder, fileName);
//            using var stream = new FileStream(path, FileMode.Create);
//            await file.CopyToAsync(stream);
//            return fileName;
//        }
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
    [Route("admin/users")]
    public class UsersController : Controller
    {
        private readonly FastFoodDbContext _context;
        private readonly IWebHostEnvironment _env;

        public UsersController(FastFoodDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ── INDEX ──────────────────────────────────────────────
        [HttpGet("")]
        public async Task<IActionResult> Index(string? search, string? roleFilter)
        {
            ViewBag.Search = search;
            ViewBag.RoleFilter = roleFilter ?? "";

            var query = _context.Users.Include(u => u.Role).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(u =>
                    u.FullName.Contains(search) ||
                    u.Email.Contains(search));

            if (!string.IsNullOrWhiteSpace(roleFilter))
                query = query.Where(u => u.Role != null && u.Role.RoleName == roleFilter);

            return View(await query.OrderByDescending(u => u.CreatedAt).ToListAsync());
        }

        // ── DETAILS ────────────────────────────────────────────
        [HttpGet("details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Orders)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null) return NotFound();
            return View(user);
        }

        // ── CREATE ─────────────────────────────────────────────
        [HttpGet("create")]
        public IActionResult Create()
        {
            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName");
            return View(new User { IsActive = true });
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(User user, IFormFile? avatarFile)
        {
            ModelState.Remove("Avatar");
            ModelState.Remove("Role");
            ModelState.Remove("Orders");
            ModelState.Remove("GoogleId");
            ModelState.Remove("CreatedAt");

            if (!string.IsNullOrWhiteSpace(user.Email) &&
                await _context.Users.AnyAsync(u => u.Email == user.Email))
            {
                ModelState.AddModelError("Email", "Email này đã được sử dụng!");
            }

            if (!ModelState.IsValid)
            {
                ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName", user.RoleId);
                return View(user);
            }

            if (avatarFile != null && avatarFile.Length > 0)
                user.Avatar = await SaveAvatarAsync(avatarFile);

            user.CreatedAt = DateTime.Now;
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã thêm tài khoản \"{user.FullName}\" thành công!";
            return RedirectToAction("Index");
        }

        // ── EDIT ───────────────────────────────────────────────
        [HttpGet("edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName", user.RoleId);
            return View(user);
        }

        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, User user, IFormFile? avatarFile)
        {
            if (id != user.UserId) return NotFound();

            ModelState.Remove("Avatar");
            ModelState.Remove("Role");
            ModelState.Remove("Orders");
            ModelState.Remove("GoogleId");
            ModelState.Remove("CreatedAt");
            ModelState.Remove("PasswordHash");

            var oldUser = await _context.Users.AsNoTracking()
                                              .FirstOrDefaultAsync(u => u.UserId == id);
            if (oldUser == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(user.Email) &&
                await _context.Users.AnyAsync(u => u.Email == user.Email && u.UserId != id))
            {
                ModelState.AddModelError("Email", "Email này đã được sử dụng!");
            }

            if (!ModelState.IsValid)
            {
                ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleName", user.RoleId);
                return View(user);
            }

            user.CreatedAt = oldUser.CreatedAt;
            user.Avatar = oldUser.Avatar;
            user.PasswordHash = string.IsNullOrWhiteSpace(user.PasswordHash)
                                ? oldUser.PasswordHash
                                : user.PasswordHash;

            if (avatarFile != null && avatarFile.Length > 0)
                user.Avatar = await SaveAvatarAsync(avatarFile);

            _context.Update(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã cập nhật tài khoản \"{user.FullName}\"!";
            return RedirectToAction("Index");
        }

        // ── DELETE AJAX ────────────────────────────────────────
        [HttpPost("delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                    return Json(new { success = false, message = "Không tìm thấy tài khoản!" });

                DeleteAvatarFile(user.Avatar);
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch
            {
                return Json(new { success = false, message = "Không thể xóa (có dữ liệu liên quan)!" });
            }
        }

        // ── TOGGLE ACTIVE AJAX ─────────────────────────────────
        [HttpPost("toggle-active/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return Json(new { success = false });

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return Json(new { success = true, isActive = user.IsActive });
        }

        // ── HELPERS ────────────────────────────────────────────
        private async Task<string> SaveAvatarAsync(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "images", "avatars");
            Directory.CreateDirectory(folder);
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var path = Path.Combine(folder, fileName);
            await using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return fileName;
        }

        private void DeleteAvatarFile(string? fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return;
            var path = Path.Combine(_env.WebRootPath, "images", "avatars", fileName);
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
        }
    }
}
