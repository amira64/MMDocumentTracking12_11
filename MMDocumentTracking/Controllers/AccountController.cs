using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MMDocumentTracking.Data;
using MMDocumentTracking.Models;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace MMDocumentTracking.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // ========== Registration ==========
       
       
        [HttpGet]
        public IActionResult Register()
        {
            // جهّز القوائم للعرض في View
            ViewBag.Institutions = new List<string>
            {
                "بلدية مسقط",
                "بلدية السيب",
                "بلدية مطرح",
                "بلدية العامرات",
                "بلدية بوشر",
                "بلدية قريات"
            };

            ViewBag.Departments = new List<string>
            {
                "دائرة تقنية المعلومات",
                "دائرة نظم المعلومات",
                "دائرة الوثائق",
                "دائرة الموارد البشرية"
            };

            return View();
        }

       
        [HttpPost]
        public IActionResult Register(string username, string email, string password, string confirmPassword, string role, string institution, string department)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(email))
            {
                ViewBag.Error = "يرجى إدخال جميع الحقول المطلوبة.";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "كلمة المرور غير متطابقة.";
                return View();
            }

            // التحقق من أن المستخدم غير مسجل مسبقًا
            var existingUser = _context.Users.FirstOrDefault(u => u.Username == username);
            if (existingUser != null)
            {
                ViewBag.Error = "اسم المستخدم مستخدم بالفعل.";
                return View();
            }

            // تشفير كلمة المرور
            string hashedPassword = HashPassword(password);

            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = hashedPassword,
                Role = role ?? "User",
                Institution = institution,
                Department = department
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            ViewBag.Message = "تم إنشاء الحساب بنجاح!";
            return RedirectToAction("Login");
        }


        // ========== Login ==========
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "يرجى إدخال اسم المستخدم وكلمة المرور.";
                return View();
            }

            string hashedPassword = HashPassword(password);

            var user = _context.Users.FirstOrDefault(u =>
                u.Username == username && u.PasswordHash == hashedPassword);

            if (user != null)
            {
                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("Role", user.Role);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "بيانات الدخول غير صحيحة.";
            return View();
        }

        // ========== Logout ==========
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ========== Helper: Hashing ==========
        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hashedBytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
            }
        }
    }
}
