//using Microsoft.AspNetCore.Mvc;
//using web_fastfood_Snakoo.DAL;
//using web_fastfood_Snakoo.Models;

//namespace web_fastfood_Snakoo.Controllers
//{
//    public class AccountController : Controller
//    {
//        private readonly UserDAL _userDAL;

//        public AccountController(UserDAL userDAL)
//        {
//            _userDAL = userDAL;
//        }

//        public IActionResult Login()
//        {
//            return View();
//        }

//        [HttpPost]
//        public IActionResult Login(string email, string password)
//        {
//            var user = _userDAL.GetUserByEmail(email);

//            if (user == null || user.PasswordHash != password)
//            {
//                ViewBag.Error = "Email hoặc mật khẩu không đúng";
//                return View();
//            }

//            HttpContext.Session.SetInt32("UserId", user.UserId);
//            HttpContext.Session.SetString("FullName", user.FullName);
//            HttpContext.Session.SetInt32("RoleId", user.RoleId);

//            return RedirectToAction("Index", "Home");
//        }

//        public IActionResult Register()
//        {
//            return View();
//        }

//        [HttpPost]
//        public IActionResult Register(User model)
//        {
//            if (_userDAL.EmailExists(model.Email))
//            {
//                ViewBag.Error = "Email đã tồn tại";
//                return View();
//            }

//            _userDAL.CreateUser(model);
//            return RedirectToAction("Login");
//        }

//        public IActionResult Logout()
//        {
//            HttpContext.Session.Clear();
//            return RedirectToAction("Login");
//        }
//    }
//}
//using Microsoft.AspNetCore.Mvc;
//using web_fastfood_Snakoo.DAL;
//using web_fastfood_Snakoo.Models;

//namespace web_fastfood_Snakoo.Controllers
//{
//    public class AccountController : Controller
//    {
//        private readonly UserDAL _userDAL;

//        public AccountController(UserDAL userDAL)
//        {
//            _userDAL = userDAL;
//        }

//        // ================= LOGIN =================
//        public IActionResult Login()
//        {
//            return View();
//        }

//        [HttpPost]
//        public IActionResult Login(string email, string password)
//        {
//            var user = _userDAL.GetUserLogin(email, password);

//            if (user == null)
//            {
//                ViewBag.Error = "Email hoặc mật khẩu không đúng";
//                return View();
//            }

//            HttpContext.Session.SetInt32("UserId", user.UserId);
//            HttpContext.Session.SetString("FullName", user.FullName);
//            HttpContext.Session.SetInt32("RoleId", user.RoleId);

//            // ADMIN
//            if (user.RoleId == 1)
//                return RedirectToAction("Index", "Admin");

//            // USER
//            return RedirectToAction("Index", "Home");
//        }

//        // ================= REGISTER =================
//        public IActionResult Register()
//        {
//            return View();
//        }

//        [HttpPost]
//        public IActionResult Register(User model)
//        {
//            if (_userDAL.EmailExists(model.Email))
//            {
//                ViewBag.Error = "Email đã tồn tại";
//                return View();
//            }

//            // đảm bảo đủ 6 thông tin
//            if (string.IsNullOrEmpty(model.FullName) ||
//                string.IsNullOrEmpty(model.Email) ||
//                string.IsNullOrEmpty(model.PasswordHash) ||
//                string.IsNullOrEmpty(model.Phone) ||
//                string.IsNullOrEmpty(model.Address))
//            {
//                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin";
//                return View();
//            }

//            _userDAL.Register(model);
//            return RedirectToAction("Login");
//        }

//        // ================= LOGOUT =================
//        public IActionResult Logout()
//        {
//            HttpContext.Session.Clear();
//            return RedirectToAction("Login");
//        }
//    }
//}
//using Microsoft.AspNetCore.Mvc;
//using web_fastfood_Snakoo.DAL;
//using web_fastfood_Snakoo.Models;

//namespace web_fastfood_Snakoo.Controllers
//{
//    public class AccountController : Controller
//    {
//        private readonly UserDAL _userDAL;

//        // GIỐNG MẪU: tự new DAL từ IConfiguration
//        public AccountController(IConfiguration configuration)
//        {
//            _userDAL = new UserDAL(configuration);
//        }

//        // ==================== ĐĂNG NHẬP ====================
//        [HttpGet]
//        public IActionResult Login(string? returnUrl = null)
//        {
//            ViewBag.ReturnUrl = returnUrl;
//            return View();
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public IActionResult Login(string email, string password, bool remember = false, string? returnUrl = null)
//        {
//            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
//            {
//                TempData["Error"] = "Vui lòng nhập email và mật khẩu!";
//                return View();
//            }

//            var user = _userDAL.GetUserByEmail(email.Trim());

//            if (user == null)
//            {
//                TempData["Error"] = "Email hoặc mật khẩu không đúng!";
//                return View();
//            }

//            // so mật khẩu (HASH)
//            var hash = UserDAL.HashPassword(password.Trim());
//            if (user.PasswordHash != hash)
//            {
//                TempData["Error"] = "Email hoặc mật khẩu không đúng!";
//                return View();
//            }

//            if (!user.IsActive)
//            {
//                TempData["Error"] = "Tài khoản đã bị khóa!";
//                return View();
//            }

//            // ====== LƯU SESSION ======
//            HttpContext.Session.SetInt32("UserId", user.UserId);
//            HttpContext.Session.SetString("FullName", user.FullName);
//            HttpContext.Session.SetString("Email", user.Email);
//            HttpContext.Session.SetInt32("RoleId", user.RoleId);

//            // ====== GHI NHỚ ĐĂNG NHẬP ======
//            if (remember)
//            {
//                var cookieOptions = new CookieOptions
//                {
//                    Expires = DateTime.Now.AddDays(30),
//                    HttpOnly = true,
//                    Secure = Request.IsHttps,
//                    SameSite = SameSiteMode.Lax
//                };

//                Response.Cookies.Append("UserId", user.UserId.ToString(), cookieOptions);
//                Response.Cookies.Append("FullName", user.FullName, cookieOptions);
//                Response.Cookies.Append("Email", user.Email, cookieOptions);
//                Response.Cookies.Append("RoleId", user.RoleId.ToString(), cookieOptions);
//            }

//            // ====== PHÂN QUYỀN ======
//            if (user.RoleId == 1) // ADMIN
//            {
//                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
//            }

//            // USER / GUEST
//            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
//                return Redirect(returnUrl);

//            TempData["Success"] = $"Xin chào {user.FullName}!";
//            return RedirectToAction("Index", "Home");
//        }

//        // ==================== ĐĂNG KÝ ====================
//        [HttpGet]
//        public IActionResult Register()
//        {
//            return View();
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public IActionResult Register(
//            string fullName,
//            string email,
//            string password,
//            string phone,
//            string address)
//        {
//            // ĐỦ 6 THÔNG TIN
//            if (string.IsNullOrWhiteSpace(fullName) ||
//                string.IsNullOrWhiteSpace(email) ||
//                string.IsNullOrWhiteSpace(password) ||
//                string.IsNullOrWhiteSpace(phone) ||
//                string.IsNullOrWhiteSpace(address))
//            {
//                TempData["Error"] = "Vui lòng nhập đầy đủ thông tin!";
//                return View();
//            }

//            if (password.Length < 6)
//            {
//                TempData["Error"] = "Mật khẩu phải từ 6 ký tự trở lên!";
//                return View();
//            }

//            if (_userDAL.EmailExists(email.Trim()))
//            {
//                TempData["Error"] = "Email này đã được đăng ký!";
//                return View();
//            }

//            var newUser = new User
//            {
//                FullName = fullName.Trim(),
//                Email = email.Trim(),
//                PasswordHash = password.Trim(), // DAL sẽ hash
//                Phone = phone.Trim(),
//                Address = address.Trim(),
//                RoleId = 2,     // GUEST
//                IsActive = true
//            };

//            _userDAL.CreateUser(newUser);

//            TempData["Success"] = "Đăng ký thành công! Mời bạn đăng nhập.";
//            return RedirectToAction("Login");
//        }

//        // ==================== ĐĂNG XUẤT ====================
//        [HttpGet]
//        public IActionResult Logout()
//        {
//            HttpContext.Session.Clear();

//            Response.Cookies.Delete("UserId");
//            Response.Cookies.Delete("FullName");
//            Response.Cookies.Delete("Email");
//            Response.Cookies.Delete("RoleId");

//            TempData["Success"] = "Đăng xuất thành công!";
//            return RedirectToAction("Index", "Home");
//        }
//    }
//}
//using Microsoft.AspNetCore.Mvc;
//using web_fastfood_Snakoo.DAL;
//using web_fastfood_Snakoo.Models;

//namespace web_fastfood_Snakoo.Controllers
//{
//    public class AccountController : Controller
//    {
//        private readonly UserDAL _userDAL;

//        public AccountController(IConfiguration configuration)
//        {
//            _userDAL = new UserDAL(configuration);
//        }

//        // ==================== LOGIN ====================
//        [HttpGet]
//        public IActionResult Login(string? returnUrl = null)
//        {
//            ViewBag.ReturnUrl = returnUrl;
//            return View();
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public IActionResult Login(string Email, string Password, bool remember = false, string? returnUrl = null)
//        {
//            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
//            {
//                TempData["Error"] = "Vui lòng nhập email và mật khẩu!";
//                return View();
//            }

//            var user = _userDAL.GetUserByEmail(Email.Trim());
//            if (user == null)
//            {
//                TempData["Error"] = "Email hoặc mật khẩu không đúng!";
//                return View();
//            }

//            var hash = UserDAL.HashPassword(Password.Trim());
//            if (user.PasswordHash != hash)
//            {
//                TempData["Error"] = "Email hoặc mật khẩu không đúng!";
//                return View();
//            }

//            if (!user.IsActive)
//            {
//                TempData["Error"] = "Tài khoản đã bị khóa!";
//                return View();
//            }

//            HttpContext.Session.SetInt32("UserId", user.UserId);
//            HttpContext.Session.SetString("FullName", user.FullName);
//            HttpContext.Session.SetString("Email", user.Email);
//            HttpContext.Session.SetInt32("RoleId", user.RoleId);

//            if (remember)
//            {
//                var opt = new CookieOptions
//                {
//                    Expires = DateTime.Now.AddDays(30),
//                    HttpOnly = true,
//                    Secure = Request.IsHttps,
//                    SameSite = SameSiteMode.Lax
//                };

//                Response.Cookies.Append("UserId", user.UserId.ToString(), opt);
//                Response.Cookies.Append("FullName", user.FullName, opt);
//                Response.Cookies.Append("Email", user.Email, opt);
//                Response.Cookies.Append("RoleId", user.RoleId.ToString(), opt);
//            }

//            if (user.RoleId == 1)
//                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

//            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
//                return Redirect(returnUrl);

//            return RedirectToAction("Index", "Home");
//        }

//       [HttpPost]
//[ValidateAntiForgeryToken]
//public IActionResult Register(
//    string fullName,
//    string email,
//    string password,
//    string phone,
//    string address)
//{
//    if (string.IsNullOrWhiteSpace(fullName) ||
//        string.IsNullOrWhiteSpace(email) ||
//        string.IsNullOrWhiteSpace(password) ||
//        string.IsNullOrWhiteSpace(phone) ||
//        string.IsNullOrWhiteSpace(address))
//    {
//        ViewBag.Error = "Vui lòng nhập đầy đủ thông tin!";
//        return View();
//    }

//    // Check confirm password nếu muốn (tạm thời để client làm)
//    // string confirmPassword = Request.Form["confirmPassword"];
//    // if (confirmPassword != password) { ViewBag.Error = "Mật khẩu xác nhận không khớp!"; return View(); }

//    if (_userDAL.EmailExists(email))
//    {
//        ViewBag.Error = "Email đã tồn tại!";
//        return View();
//    }

//    var user = new User
//    {
//        FullName = fullName.Trim(),
//        Email    = email.Trim().ToLower(),
//        PasswordHash = password,           // DAL sẽ hash
//        Phone    = phone.Trim(),
//        Address  = address.Trim(),
//        RoleId   = 2,
//        IsActive = true
//    };

//    try
//    {
//        _userDAL.CreateUser(user);
//        TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
//        return RedirectToAction("Login");
//    }
//    catch (Exception ex)
//    {
//        ViewBag.Error = "Có lỗi xảy ra: " + ex.Message;
//        return View();
//    }
//}


//        // ==================== LOGOUT ====================
//        public IActionResult Logout()
//        {
//            HttpContext.Session.Clear();

//            Response.Cookies.Delete("UserId");
//            Response.Cookies.Delete("FullName");
//            Response.Cookies.Delete("Email");
//            Response.Cookies.Delete("RoleId");

//            return RedirectToAction("Index", "Home");
//        }
//    }
//}
//using Microsoft.AspNetCore.Mvc;
//using web_fastfood_Snakoo.DAL;
//using web_fastfood_Snakoo.Models;

//namespace web_fastfood_Snakoo.Controllers
//{
//    public class AccountController : Controller
//    {
//        private readonly UserDAL _userDAL;

//        public AccountController(IConfiguration configuration)
//        {
//            _userDAL = new UserDAL(configuration);
//        }

//        // ==================== LOGIN ====================
//        [HttpGet]
//        public IActionResult Login(string? returnUrl = null)
//        {
//            ViewBag.ReturnUrl = returnUrl;
//            return View();
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public IActionResult Login(string Email, string Password, bool remember = false, string? returnUrl = null)
//        {
//            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
//            {
//                TempData["Error"] = "Vui lòng nhập email và mật khẩu!";
//                return View();
//            }

//            var user = _userDAL.GetUserByEmail(Email.Trim());
//            if (user == null)
//            {
//                TempData["Error"] = "Email hoặc mật khẩu không đúng!";
//                return View();
//            }

//            var hash = UserDAL.HashPassword(Password.Trim());
//            if (user.PasswordHash != hash)
//            {
//                TempData["Error"] = "Email hoặc mật khẩu không đúng!";
//                return View();
//            }

//            if (!user.IsActive)
//            {
//                TempData["Error"] = "Tài khoản đã bị khóa!";
//                return View();
//            }

//            HttpContext.Session.SetInt32("UserId", user.UserId);
//            HttpContext.Session.SetString("FullName", user.FullName);
//            HttpContext.Session.SetString("Email", user.Email);
//            HttpContext.Session.SetInt32("RoleId", user.RoleId);

//            if (remember)
//            {
//                var opt = new CookieOptions
//                {
//                    Expires = DateTime.Now.AddDays(30),
//                    HttpOnly = true,
//                    Secure = Request.IsHttps,
//                    SameSite = SameSiteMode.Lax
//                };
//                Response.Cookies.Append("UserId", user.UserId.ToString(), opt);
//                Response.Cookies.Append("FullName", user.FullName, opt);
//                Response.Cookies.Append("Email", user.Email, opt);
//                Response.Cookies.Append("RoleId", user.RoleId.ToString(), opt);
//            }

//            if (user.RoleId == 1)
//                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

//            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
//                return Redirect(returnUrl);

//            return RedirectToAction("Index", "Home");
//        }
//        //[HttpPost]
//        //[ValidateAntiForgeryToken]
//        //public IActionResult Login(string Email, string Password, bool remember = false, string? returnUrl = null)
//        //{
//        //    if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
//        //    {
//        //        TempData["Error"] = "Vui lòng nhập email và mật khẩu!";
//        //        return View();
//        //    }

//        //    var user = _userDAL.GetUserByEmail(Email.Trim());
//        //    if (user == null)
//        //    {
//        //        TempData["Error"] = "Email hoặc mật khẩu không đúng!";
//        //        return View();
//        //    }

//        //    var hash = UserDAL.HashPassword(Password.Trim());
//        //    if (user.PasswordHash != hash)
//        //    {
//        //        TempData["Error"] = "Email hoặc mật khẩu không đúng!";
//        //        return View();
//        //    }

//        //    if (!user.IsActive)
//        //    {
//        //        TempData["Error"] = "Tài khoản đã bị khóa!";
//        //        return View();
//        //    }

//        //    // Lưu session (bọc try-catch để bắt lỗi nếu session chưa config)
//        //    try
//        //    {
//        //        HttpContext.Session.SetInt32("UserId", user.UserId);
//        //        HttpContext.Session.SetString("FullName", user.FullName ?? "Unknown");
//        //        HttpContext.Session.SetString("Email", user.Email);
//        //        HttpContext.Session.SetInt32("RoleId", user.RoleId);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        TempData["Error"] = "Lỗi lưu session: " + ex.Message;
//        //        return View();
//        //    }

//        //    // Remember me cookie
//        //    if (remember)
//        //    {
//        //        var opt = new CookieOptions
//        //        {
//        //            Expires = DateTime.Now.AddDays(30),
//        //            HttpOnly = true,
//        //            Secure = Request.IsHttps,
//        //            SameSite = SameSiteMode.Lax
//        //        };
//        //        Response.Cookies.Append("UserId", user.UserId.ToString(), opt);
//        //        Response.Cookies.Append("FullName", user.FullName ?? "", opt);
//        //        Response.Cookies.Append("Email", user.Email, opt);
//        //        Response.Cookies.Append("RoleId", user.RoleId.ToString(), opt);
//        //    }

//        //    // DEBUG rõ ràng
//        //    TempData["DebugRole"] = $"RoleId lấy được từ DB: {user.RoleId}";
//        //    TempData["DebugUser"] = $"User: {user.Email} - RoleId: {user.RoleId}";

//        //    // Redirect theo role
//        //    if (user.RoleId == 1)
//        //    {
//        //        TempData["DebugRedirect"] = "Đang chuyển đến Admin Dashboard (RoleId = 1)";
//        //        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
//        //    }

//        //    // Nếu có returnUrl hợp lệ
//        //    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
//        //    {
//        //        return Redirect(returnUrl);
//        //    }

//        //    TempData["DebugRedirect"] = "Không phải admin, chuyển về Home";
//        //    return RedirectToAction("Index", "Home");
//        //}
//        // ==================== REGISTER - THÊM PHẦN NÀY ====================
//        [HttpGet]
//        public IActionResult Register()
//        {
//            return View();   // <-- Đây là dòng quan trọng nhất, trả về view Register.cshtml
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public IActionResult Register(
//            string fullName,
//            string email,
//            string password,
//            string phone,
//            string address)
//        {
//            if (string.IsNullOrWhiteSpace(fullName) ||
//                string.IsNullOrWhiteSpace(email) ||
//                string.IsNullOrWhiteSpace(password) ||
//                string.IsNullOrWhiteSpace(phone) ||
//                string.IsNullOrWhiteSpace(address))
//            {
//                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin!";
//                return View();
//            }

//            if (_userDAL.EmailExists(email))
//            {
//                ViewBag.Error = "Email đã tồn tại!";
//                return View();
//            }

//            var user = new User
//            {
//                FullName = fullName.Trim(),
//                Email = email.Trim().ToLower(),
//                PasswordHash = password,           // DAL sẽ hash
//                Phone = phone.Trim(),
//                Address = address.Trim(),
//                RoleId = 2,
//                IsActive = true
//            };

//            try
//            {
//                _userDAL.CreateUser(user);
//                TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
//                return RedirectToAction("Login");
//            }
//            catch (Exception ex)
//            {
//                ViewBag.Error = "Có lỗi xảy ra: " + ex.Message;
//                return View();
//            }
//        }

//        // ==================== LOGOUT ====================
//        public IActionResult Logout()
//        {
//            HttpContext.Session.Clear();
//            Response.Cookies.Delete("UserId");
//            Response.Cookies.Delete("FullName");
//            Response.Cookies.Delete("Email");
//            Response.Cookies.Delete("RoleId");
//            return RedirectToAction("Index", "Home");
//        }

//        [HttpGet]
//        public IActionResult Profile()
//        {
//            if (HttpContext.Session.GetString("FullName") == null)
//            {
//                return RedirectToAction("Login");
//            }
//            // Lấy thêm info user nếu cần
//            ViewBag.FullName = HttpContext.Session.GetString("FullName");
//            ViewBag.Email = HttpContext.Session.GetString("Email");
//            return View(); // Tạo view Profile.cshtml sau
//        }
//    }
//}
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using web_fastfood_Snakoo.DAL;
using web_fastfood_Snakoo.Models;

namespace web_fastfood_Snakoo.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserDAL _userDAL;

        public AccountController(IConfiguration configuration)
        {
            _userDAL = new UserDAL(configuration);
        }

        // ==================== LOGIN ====================
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string Email, string Password, bool remember = false, string? returnUrl = null)
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                TempData["Error"] = "Vui lòng nhập email và mật khẩu!";
                return View();
            }

            var user = _userDAL.GetUserByEmail(Email.Trim());
            if (user == null)
            {
                TempData["Error"] = "Email hoặc mật khẩu không đúng!";
                return View();
            }

            //var hash = UserDAL.HashPassword(Password.Trim());
            //if (user.PasswordHash != hash)
            //{
            //    TempData["Error"] = "Email hoặc mật khẩu không đúng!";
            //    return View();
            //}
            if (user.PasswordHash != Password.Trim())
            {
                TempData["Error"] = "Email hoặc mật khẩu không đúng!";
                return View();
            }

            if (!user.IsActive)
            {
                TempData["Error"] = "Tài khoản đã bị khóa!";
                return View();
            }

            // Lưu thông tin vào Session
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("FullName", user.FullName);
            HttpContext.Session.SetString("Email", user.Email);
            HttpContext.Session.SetString("Phone", user.Phone ?? "");  // ← THÊM DÒNG NÀY (để Checkout lấy được Phone)
            HttpContext.Session.SetInt32("RoleId", user.RoleId);

            // Lưu cookie nếu remember me
            if (remember)
            {
                var opt = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(30),
                    HttpOnly = true,
                    Secure = Request.IsHttps,
                    SameSite = SameSiteMode.Lax
                };
                Response.Cookies.Append("UserId", user.UserId.ToString(), opt);
                Response.Cookies.Append("FullName", user.FullName, opt);
                Response.Cookies.Append("Email", user.Email, opt);
                Response.Cookies.Append("Phone", user.Phone ?? "", opt);  // ← THÊM DÒNG NÀY (tùy chọn, nếu bạn muốn lưu Phone vào cookie)
                Response.Cookies.Append("RoleId", user.RoleId.ToString(), opt);
                HttpContext.Session.SetString("Avatar", user.Avatar ?? ""); // ← LUÔN LUÔN LƯU
            }

            if (user.RoleId == 1)
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // ==================== REGISTER ====================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(
            string fullName,
            string email,
            string password,
            string phone,
            string address)
        {
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(address))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin!";
                return View();
            }

            if (_userDAL.EmailExists(email))
            {
                ViewBag.Error = "Email đã tồn tại!";
                return View();
            }

            var user = new User
            {
                FullName = fullName.Trim(),
                Email = email.Trim().ToLower(),
                PasswordHash = password, // DAL sẽ hash
                Phone = phone.Trim(),
                Address = address.Trim(),
                RoleId = 2,
                IsActive = true
            };

            try
            {
                _userDAL.CreateUser(user);
                TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Có lỗi xảy ra: " + ex.Message;
                return View();
            }
        }
        [HttpGet]
        public async Task<IActionResult> GoogleCallback(string? returnUrl = null, string? remoteError = null)
        {
            if (remoteError != null)
            {
                TempData["Error"] = $"Lỗi từ Google: {remoteError}";
                return RedirectToAction("Login");
            }

            // Sửa scheme ở đây
            var info = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!info.Succeeded)
            {
                TempData["Error"] = "Không thể đăng nhập từ Google.";
                return RedirectToAction("Login");
            }

            // Lấy thông tin từ Google
            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            var name = info.Principal.FindFirstValue(ClaimTypes.Name);
            var googleId = info.Principal.FindFirstValue(ClaimTypes.NameIdentifier);

            // Kiểm tra user tồn tại chưa
            var user = _userDAL.GetUserByEmail(email);
            if (user == null)
            {
                user = new User
                {
                    Email = email,
                    FullName = name ?? "Google User",
                    Phone = "",
                    Address = "",
                    PasswordHash = "",
                    RoleId = 2,
                    IsActive = true,
                    GoogleId = googleId // Nếu bạn thêm cột này
                };
                _userDAL.CreateUser(user);
            }

            // Lưu Session
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("FullName", user.FullName);
            HttpContext.Session.SetString("Email", user.Email);
            HttpContext.Session.SetString("Phone", user.Phone ?? "");
            HttpContext.Session.SetInt32("RoleId", user.RoleId);
            HttpContext.Session.SetString("Avatar", user.Avatar ?? "");

            // Sign in cookie
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                info.Principal,
                info.Properties);

            // Xóa external cookie (nếu có)
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return Redirect(returnUrl ?? "/");
        }

        [HttpGet]
        public IActionResult GoogleLogin(string? returnUrl = null)
        {
            var redirectUrl = Url.Action("GoogleCallback", "Account", new { returnUrl });
            var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }
        // ==================== LOGOUT ====================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            Response.Cookies.Delete("UserId");
            Response.Cookies.Delete("FullName");
            Response.Cookies.Delete("Email");
            Response.Cookies.Delete("RoleId");
            return RedirectToAction("Index", "Home");
        }

        // ==================== PROFILE ====================
        [HttpGet]
        public IActionResult Profile()
        {
            if (HttpContext.Session.GetString("FullName") == null)
            {
                return RedirectToAction("Login");
            }

            ViewBag.FullName = HttpContext.Session.GetString("FullName");
            ViewBag.Email = HttpContext.Session.GetString("Email");
            return View();
        }

        // ==================== CHECK LOGIN STATUS (CHO JAVASCRIPT) ====================
        [HttpGet]
        public IActionResult CheckLogin()
        {
            bool isLoggedIn = HttpContext.Session.GetInt32("UserId") > 0;
            return Json(new { isAuthenticated = isLoggedIn });
        }
    }
}