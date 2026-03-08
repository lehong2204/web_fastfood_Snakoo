////using Microsoft.EntityFrameworkCore;
////using web_fastfood_Snakoo.Data;

////var builder = WebApplication.CreateBuilder(args);

////// Add services to the container.
////builder.Services.AddControllersWithViews();
////// ADD DB CONTEXT
////builder.Services.AddDbContext<FastFoodDbContext>(options =>
////    options.UseSqlServer(builder.Configuration.GetConnectionString("FastFoodDB"))
////);
////var app = builder.Build();

////// Configure the HTTP request pipeline.
////if (!app.Environment.IsDevelopment())
////{
////    app.UseExceptionHandler("/Home/Error");
////    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
////    app.UseHsts();
////}

////app.UseHttpsRedirection();
////app.UseRouting();

////app.UseAuthorization();

////app.MapStaticAssets();

//////app.MapControllerRoute(
//////    name: "default",
//////    pattern: "{controller=Home}/{action=Index}/{id?}")
//////    .WithStaticAssets();
////app.MapControllerRoute(
////    name: "default",
////    pattern: "{controller=Dashboard}/{action=Index}/{id?}",
////    defaults: new { area = "Admin" }
////).WithStaticAssets();


////app.Run();
////using Microsoft.EntityFrameworkCore;
////using web_fastfood_Snakoo.Data;

////var builder = WebApplication.CreateBuilder(args);

////// Add services
////builder.Services.AddControllersWithViews();

////// DB Context
////builder.Services.AddDbContext<FastFoodDbContext>(options =>
////    options.UseSqlServer(builder.Configuration.GetConnectionString("FastFoodDB"))
////);

////var app = builder.Build();

////// Middleware
////if (!app.Environment.IsDevelopment())
////{
////    app.UseExceptionHandler("/Home/Error");
////    app.UseHsts();
////}

////app.UseHttpsRedirection();
////app.UseStaticFiles();   // ?? QUAN TR?NG (avatar, images)

////app.UseRouting();
////app.UseAuthorization();

///////* ================= ROUTE AREA (PH?I ??T TR??C) ================= */
//////app.MapControllerRoute(
//////    name: "areas",
//////    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
//////);
//////app.MapControllerRoute(
//////    name: "default",
//////    pattern: "{controller=Dashboard}/{action=Index}/{id?}",
//////    defaults: new { area = "Admin" }
//////).WithStaticAssets();

//using Microsoft.AspNetCore.Authentication.Cookies;
/////* ================= ROUTE TH??NG ================= */
////app.MapControllerRoute(
////    name: "default",
////    pattern: "{controller=Home}/{action=Index}/{id?}"
////);

////app.Run();
////using Microsoft.EntityFrameworkCore;
////using web_fastfood_Snakoo.Data;
////using web_fastfood_Snakoo.DAL;

////var builder = WebApplication.CreateBuilder(args);

////// Add services
////builder.Services.AddControllersWithViews();

////// ?? ??NG KÝ UserDAL
////builder.Services.AddScoped<UserDAL>();

////// DB Context
////builder.Services.AddDbContext<FastFoodDbContext>(options =>
////    options.UseSqlServer(builder.Configuration.GetConnectionString("FastFoodDB"))
////);

////var app = builder.Build();

////// Middleware
////if (!app.Environment.IsDevelopment())
////{
////    app.UseExceptionHandler("/Home/Error");
////    app.UseHsts();
////}

////app.UseHttpsRedirection();
////app.UseStaticFiles();

////app.UseRouting();
////app.UseAuthorization();

////app.MapControllerRoute(
////    name: "default",
////    pattern: "{controller=Home}/{action=Index}/{id?}"
////);

////app.Run();
////using Microsoft.EntityFrameworkCore;
////using web_fastfood_Snakoo.DAL;
////using web_fastfood_Snakoo.Data;
////using Microsoft.AspNetCore.Authentication.Cookies;
////using Microsoft.AspNetCore.Authentication.Google;

////var builder = WebApplication.CreateBuilder(args);


////// Add services to the container.
////builder.Services.AddControllersWithViews();
////builder.Services.AddSession();

////// ?? ??NG KÝ UserDAL (scoped ?? inject vào controller)
////builder.Services.AddScoped<UserDAL>();

////// DB Context
////builder.Services.AddDbContext<FastFoodDbContext>(options =>
////    options.UseSqlServer(builder.Configuration.GetConnectionString("FastFoodDB")));

////// === THÊM SESSION (?? HttpContext.Session ho?t ??ng) ===
////builder.Services.AddDistributedMemoryCache(); // Cache in-memory cho dev (production nên dùng Redis/SQL)
////builder.Services.AddSession(options =>
////{
////    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session h?t h?n sau 30 phút không ho?t ??ng
////    options.Cookie.HttpOnly = true;                 // B?o m?t cookie
////    options.Cookie.IsEssential = true;              // B?t bu?c cookie (GDPR compliant)
////    options.Cookie.SameSite = SameSiteMode.Lax;     // Tránh v?n ?? CSRF
////});
////builder.Services.ConfigureApplicationCookie(options =>
////{
////    options.LoginPath = "/Account/Login";
////});
////// C?u hình Google Authentication
////builder.Services.AddAuthentication(options =>
////{
////    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
////    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
////})
////.AddCookie()
////.AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
////{
////    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
////    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
////    options.CallbackPath = "/signin-google";
////});

////var app = builder.Build();

////// Configure the HTTP request pipeline.
////if (!app.Environment.IsDevelopment())
////{
////    app.UseExceptionHandler("/Home/Error");
////    app.UseHsts();
////}


//////app.MapControllerRoute(
//////    name: "default",
//////    pattern: "{controller=Dashboard}/{action=Index}/{id?}",
//////    defaults: new { area = "Admin" }
//////).WithStaticAssets();

////app.UseHttpsRedirection();
////app.UseStaticFiles();

////app.UseRouting();

////// === THÊM SESSION VÀO PIPELINE (ph?i thêm ? ?ây, tr??c Authorization và MapControllerRoute) ===
////app.UseSession();

////app.UseAuthorization();

////app.MapControllerRoute(
////    name: "default",
////    pattern: "{controller=Home}/{action=Index}/{id?}");

////app.Run();

using Microsoft.EntityFrameworkCore;
using web_fastfood_Snakoo.DAL;
using web_fastfood_Snakoo.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;

var builder = WebApplication.CreateBuilder(args);

// =======================
// ADD SERVICES
// =======================

// MVC
builder.Services.AddControllersWithViews();

// DB Context
builder.Services.AddDbContext<FastFoodDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("FastFoodDB")
    )
);

// UserDAL
builder.Services.AddScoped<UserDAL>();

// Session (ch? c?n khai báo 1 l?n)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// Authentication (Cookie + Google)
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/Account/Login";
})
.AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
    options.CallbackPath = "/signin-google";
});

var app = builder.Build();

// =======================
// CONFIGURE PIPELINE
// =======================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ?? Th? t? QUAN TR?NG
app.UseSession();
app.UseAuthentication();   // PH?I có
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
//using Microsoft.EntityFrameworkCore;
//using web_fastfood_Snakoo.DAL;
//using web_fastfood_Snakoo.Data;
//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Authentication.Google;

//var builder = WebApplication.CreateBuilder(args);

//// =======================
//// SERVICES
//// =======================

//// MVC
//builder.Services.AddControllersWithViews();

//// DB Context
//builder.Services.AddDbContext<FastFoodDbContext>(options =>
//    options.UseSqlServer(
//        builder.Configuration.GetConnectionString("FastFoodDB")
//    )
//);

//// UserDAL
//builder.Services.AddScoped<UserDAL>();

//// Session
//builder.Services.AddDistributedMemoryCache();
//builder.Services.AddSession(options =>
//{
//    options.IdleTimeout = TimeSpan.FromMinutes(30);
//    options.Cookie.HttpOnly = true;
//    options.Cookie.IsEssential = true;
//    options.Cookie.SameSite = SameSiteMode.Lax;
//});

//// Authentication (Cookie + Google)
//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
//    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
//})
//.AddCookie(options =>
//{
//    options.LoginPath = "/Account/Login";
//})
//.AddGoogle(options =>
//{
//    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
//    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
//    options.CallbackPath = "/signin-google";
//});

//var app = builder.Build();

//// =======================
//// PIPELINE
//// =======================

//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.UseSession();
//app.UseAuthentication();   // B?T BU?C
//app.UseAuthorization();


//// =======================
//// ROUTING
//// =======================

//// Route cho Area (Admin n?u có)
//app.MapControllerRoute(
//    name: "areas",
//    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
//);

//// Route th??ng
//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}"
//);

//app.Run();