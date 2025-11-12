using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MMDocumentTracking.Data;
using MMDocumentTracking.Models;
using Rotativa.AspNetCore;
using Rotativa.AspNetCore.Options;
using System;
using System.Diagnostics;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Collections.Generic;
using Rotativa.AspNetCore.Options;

namespace MMDocumentTracking.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Dashboard(string status,string ministryOrCompany,string classification,string ImportanceClassification,string GroupFilter, DateTime? fromDate,DateTime? toDate)
        {
            var query = _context.Documents.AsQueryable();

            // فلترة حسب التاريخ
            if (fromDate.HasValue)
                query = query.Where(d => d.TransferDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(d => d.TransferDate <= toDate.Value);

            // فلاتر الحالة
            if (!string.IsNullOrEmpty(status))
                query = query.Where(d => d.Status == status);

            if (!string.IsNullOrEmpty(ministryOrCompany))
                query = query.Where(d => d.FromMinistryOrCompany == ministryOrCompany);

            if (!string.IsNullOrEmpty(classification))
                query = query.Where(d => d.Classification == classification);

            if (!string.IsNullOrEmpty(ImportanceClassification))
                query = query.Where(d => d.ImportanceClassification == ImportanceClassification);

            var results = query.ToList();

            // تأكد من وجود GroupFilter
            if (string.IsNullOrEmpty(GroupFilter))
                GroupFilter = "المديريات الخدمية";

            // تحضير Labels بناءً على GroupFilter، مع التعامل مع القيم الفارغة
            List<string> labels = new List<string>();
            if (GroupFilter == "المديريات الخدمية")
                labels = results
                    .Select(d => string.IsNullOrEmpty(d.ServiceDirectorate) ? "غير محدد" : d.ServiceDirectorate)
                    .Distinct()
                    .ToList();
            else if (GroupFilter == "دوائر مكتب الرئيس")
                labels = results
                    .Select(d => string.IsNullOrEmpty(d.PresidentOfficeDepartment) ? "غير محدد" : d.PresidentOfficeDepartment)
                    .Distinct()
                    .ToList();
            else if (GroupFilter == "المديريات المركزية")
                labels = results
                    .Select(d => string.IsNullOrEmpty(d.CentralDirectorate) ? "غير محدد" : d.CentralDirectorate)
                    .Distinct()
                    .ToList();

            // Debug: تأكد من عدد الوثائق والتصنيفات
            Console.WriteLine("Total documents: " + results.Count);
            Console.WriteLine("Labels count: " + labels.Count);

            // بناء الموديل
            var model = new DashboardViewModel
            {
                CompletedDocuments = results.Count(d => d.Status == "مكتمل"),
                CancelledDocuments = results.Count(d => d.Status == "منتهي"),
                WaitingDocuments = results.Count(d => d.Status == "قيد الإنتظار"),
                UnderProcessingDocuments = results.Count(d => d.Status == "قيد الإجراء"),
                GroupFilter = GroupFilter,
                Labels = labels,
                CompletedCounts = new List<int>(),
                CancelledCounts = new List<int>(),
                WaitingCounts = new List<int>(),
                UnderProcessingCounts = new List<int>(),
                ServiceDirectoratesCounts = new Dictionary<string, int>()
            };

            // حساب الإحصائيات لكل Label
            foreach (var lbl in labels)
            {
                int totalCount = 0;

                if (GroupFilter == "المديريات الخدمية")
                    totalCount = results.Count(d => (string.IsNullOrEmpty(d.ServiceDirectorate) ? "غير محدد" : d.ServiceDirectorate) == lbl);
                else if (GroupFilter == "دوائر مكتب الرئيس")
                    totalCount = results.Count(d => (string.IsNullOrEmpty(d.PresidentOfficeDepartment) ? "غير محدد" : d.PresidentOfficeDepartment) == lbl);
                else if (GroupFilter == "المديريات المركزية")
                    totalCount = results.Count(d => (string.IsNullOrEmpty(d.CentralDirectorate) ? "غير محدد" : d.CentralDirectorate) == lbl);

                model.ServiceDirectoratesCounts.Add(lbl, totalCount);

                if (GroupFilter == "المديريات الخدمية")
                {
                    model.CompletedCounts.Add(results.Count(d => d.Status == "مكتمل" && (string.IsNullOrEmpty(d.ServiceDirectorate) ? "غير محدد" : d.ServiceDirectorate) == lbl));
                    model.CancelledCounts.Add(results.Count(d => d.Status == "منتهي" && (string.IsNullOrEmpty(d.ServiceDirectorate) ? "غير محدد" : d.ServiceDirectorate) == lbl));
                    model.WaitingCounts.Add(results.Count(d => d.Status == "قيد الإنتظار" && (string.IsNullOrEmpty(d.ServiceDirectorate) ? "غير محدد" : d.ServiceDirectorate) == lbl));
                    model.UnderProcessingCounts.Add(results.Count(d => d.Status == "قيد الإجراء" && (string.IsNullOrEmpty(d.ServiceDirectorate) ? "غير محدد" : d.ServiceDirectorate) == lbl));
                }
                else if (GroupFilter == "دوائر مكتب الرئيس")
                {
                    model.CompletedCounts.Add(results.Count(d => d.Status == "مكتمل" && (string.IsNullOrEmpty(d.PresidentOfficeDepartment) ? "غير محدد" : d.PresidentOfficeDepartment) == lbl));
                    model.CancelledCounts.Add(results.Count(d => d.Status == "منتهي" && (string.IsNullOrEmpty(d.PresidentOfficeDepartment) ? "غير محدد" : d.PresidentOfficeDepartment) == lbl));
                    model.WaitingCounts.Add(results.Count(d => d.Status == "قيد الإنتظار" && (string.IsNullOrEmpty(d.PresidentOfficeDepartment) ? "غير محدد" : d.PresidentOfficeDepartment) == lbl));
                    model.UnderProcessingCounts.Add(results.Count(d => d.Status == "قيد الإجراء" && (string.IsNullOrEmpty(d.PresidentOfficeDepartment) ? "غير محدد" : d.PresidentOfficeDepartment) == lbl));
                }
                else if (GroupFilter == "المديريات المركزية")
                {
                    model.CompletedCounts.Add(results.Count(d => d.Status == "مكتمل" && (string.IsNullOrEmpty(d.CentralDirectorate) ? "غير محدد" : d.CentralDirectorate) == lbl));
                    model.CancelledCounts.Add(results.Count(d =>  d.Status == "منتهي" && (string.IsNullOrEmpty(d.CentralDirectorate) ? "غير محدد" : d.CentralDirectorate) == lbl));
                    model.WaitingCounts.Add(results.Count(d => d.Status == "قيد الإنتظار" && (string.IsNullOrEmpty(d.CentralDirectorate) ? "غير محدد" : d.CentralDirectorate) == lbl));
                    model.UnderProcessingCounts.Add(results.Count(d => d.Status == "قيد الإجراء" && (string.IsNullOrEmpty(d.CentralDirectorate) ? "غير محدد" : d.CentralDirectorate) == lbl));
                }
            }

            ViewBag.StatusOptions = new List<string> { "منتهي", "للمتابعة", "قيد الإجراء", "توجيهات" };
            ViewBag.Ministries = _context.Documents.Select(d => d.FromMinistryOrCompany).Distinct().ToList();
            ViewBag.Classifications = new List<string> { "وارد خارجي", "صادر خارجي", "وارد داخلي", "صادر داخلي", "صادر إلى مكتب المحافظ", "وارد مكتب المحافظ" };
            ViewBag.ImportanceClasses = new List<string> { "عادي", "مهم", "سري", "سري مكتب المحافظ", "عاجل جدا", "مذكره داخلية", "مكتوم", "محدود", "ورشة/دورة/مؤتمر" };

            return View(model);
        }


        private string GenerateChartImage(DashboardViewModel model)
        {
            int width = model.ChartWidth;
            int height = model.ChartHeight;

            using var bitmap = new Bitmap(width, height);
            using var g = Graphics.FromImage(bitmap);
            g.Clear(Color.White);

            var values = model.ServiceDirectoratesCounts.Values.ToArray();
            var labels = model.ServiceDirectoratesCounts.Keys.ToArray();
            var colors = new[] { Color.DarkGreen, Color.DarkRed, Color.Orange, Color.SteelBlue, Color.Purple, Color.Brown };

            float total = values.Sum();
            float startAngle = 0f;

            for (int i = 0; i < values.Length; i++)
            {
                float sweepAngle = (values[i] / total) * 360f;
                using var brush = new SolidBrush(colors[i % colors.Length]);
                g.FillPie(brush, 0, 0, width, height, startAngle, sweepAngle);
                startAngle += sweepAngle;
            }

            using var ms = new MemoryStream();
            bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            return "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
        }

        [HttpPost]
        public IActionResult ExportPdfWithChart(DashboardViewModel model)
        {
            model.ChartImageBase64 = GenerateChartImage(model);

            return new ViewAsPdf("DashboardPdfWithChart", model)
            {
                FileName = "Dashboard.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Landscape

            };
        }

        public IActionResult FilteredDocuments(string status)
        {
            var documents = _context.Documents
                .Where(d => d.Status == status)
                .ToList();

            ViewBag.Status = status;
            return View(documents);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        [HttpGet]
        public IActionResult SetLanguage(string culture, string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(culture))
            {
                Response.Cookies.Append(
                    CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                    new Microsoft.AspNetCore.Http.CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddYears(1),
                        IsEssential = true,
                        SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax
                    }
                );
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Index");
        }
    }
}
