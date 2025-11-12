using Rotativa.AspNetCore;
using Microsoft.EntityFrameworkCore;
using MMDocumentTracking.Data;
using Microsoft.AspNetCore.Localization;
using System.Globalization;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// =====================
// ربط قاعدة البيانات
// ===================== 
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.CommandTimeout(180)
    ));

// =====================
// إعداد Identity
// =====================
//builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
//    .AddEntityFrameworkStores<AppDbContext>()
//    .AddDefaultTokenProviders();

// =====================
// دعم التوطين (Localization)
// =====================
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// إضافة MVC مع دعم التوطين للـ Views و DataAnnotations
builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();

// =====================
// إضافة الجلسة
// =====================
builder.Services.AddSession();

// =====================
// إضافة المصادقة والتفويض
// =====================
builder.Services.AddAuthentication("CookieAuth")
    .AddCookie("CookieAuth", config =>
    {
        config.LoginPath = "/Account/Login";
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// =====================
// إعداد Rotativa مع مسار wkhtmltopdf
// =====================
RotativaConfiguration.Setup(app.Environment.WebRootPath, "Rotativa");

// =====================
// إعدادات البيئة
// =====================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// =====================
// إعداد اللغات المدعومة
// =====================
var supportedCultures = new[] { new CultureInfo("en"), new CultureInfo("ar") };

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};

// التأكد من قراءة الكوكيز لتغيير اللغة ديناميكياً
localizationOptions.RequestCultureProviders.Insert(0, new CookieRequestCultureProvider());

app.UseRequestLocalization(localizationOptions);

// =====================
// المسارات
// =====================
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

// إعداد المسارات الافتراضية
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
