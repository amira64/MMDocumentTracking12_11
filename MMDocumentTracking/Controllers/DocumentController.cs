using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using Microsoft.EntityFrameworkCore;
using MMDocumentTracking.Data;
using MMDocumentTracking.Models;
using Rotativa.AspNetCore;
using System;
using System.Collections.Generic;
using System.Linq; // make sure this is added




namespace MMDocumentTracking.Controllers
{

    public class DocumentController : Controller
    {
        private readonly AppDbContext _context;

        public DocumentController(AppDbContext context)
        {
            _context = context;
        }



        [HttpGet]
        public IActionResult DocumentEntry()
        {
            var viewModel = new CreateDocumentViewModel();
            // Load all ministries
            viewModel.AllMinistries = _context.Ministries.OrderBy(m => m.Name).ToList();

            // Classification
            viewModel.Classification = _context.Classification
                .OrderBy(c => c.Name)
                .Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = c.Name,
                    Text = c.Name
                }).ToList();

            // Importance Classification
            viewModel.ImportanceClassification = _context.ImportanceClassification
                .OrderBy(ic => ic.Name)
                .Select(ic => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = ic.Name,
                    Text = ic.Name
                }).ToList();

            // Instractions
            viewModel.Instractions = _context.Instractions
                .OrderBy(i => i.Name)
                .Select(i => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = i.Name,
                    Text = i.Name
                }).ToList();

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult DocumentEntry(CreateDocumentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // 1️⃣ Save the main document
                _context.Documents.Add(model.Document);
                _context.SaveChanges();

                // 2️⃣ Save linked ministries
                if (model.SelectedMinistryIds != null && model.SelectedMinistryIds.Any())
                {
                    foreach (var ministryId in model.SelectedMinistryIds)
                    {
                        var ministry = _context.Ministries.Find(ministryId);

                        if (ministry != null)
                        {
                            var docMinistry = new DocumentMinistry
                            {
                                DocumentId = model.Document.Id,
                                MinistryName = ministry.Name ?? "",
                                TransferDate = model.Document.TransferDate,
                                ReplyDate = model.Document.ReplyDate,
                                Status = model.Document.Status,
                                EntityNotes = model.Document.EntityNotes
                            };
                            _context.DocumentMinistries.Add(docMinistry);
                        }
                    }

                    _context.SaveChanges();
                }

                // 3️⃣ Reload data for dropdowns (if needed)
                ViewBag.Ministries = _context.Ministries.ToList();

                // 4️⃣ Show success message
                ViewBag.SuccessMessage = "تم حفظ المستند بنجاح!";
                return View(model);
            }

            // If model is invalid, reload data for dropdowns
            ViewBag.Ministries = _context.Ministries.ToList();
            return View(model);
        }
    

        
        public IActionResult Dashboard()
        {
            var model = new DashboardViewModel
            {
                CompletedDocuments = _context.Documents.Count(d => d.Status == "Completed"),
                CancelledDocuments = _context.Documents.Count(d => d.Status == "Cancelled"),
                WaitingDocuments = _context.Documents.Count(d => d.Status == "Waiting"),
                UnderProcessingDocuments = _context.Documents.Count(d => d.Status == "UnderProcessing")
            };

            return View(model);
        }



        //[HttpPost]
        //public IActionResult DocumentEntry(Document model)
        //{
        //    Console.WriteLine("➡️ دخلنا على POST DocumentEntry");

        //    if (ModelState.IsValid)
        //    {
        //        Console.WriteLine("✅ ModelState.IsValid");
        //        Console.WriteLine($"DocumentTopic: {model.DocumentTopic}");
        //        Console.WriteLine($"Classification: {model.Classification}");
        //        Console.WriteLine($"ImportanceClassification: {model.ImportanceClassification}");

        //        _context.Documents.Add(model);
        //        _context.SaveChanges();

        //        // الرسالة تبقى في نفس الصفحة
        //        ViewBag.SuccessMessage = "تم حفظ الوثيقة بنجاح ✅";
        //        ModelState.Clear(); // يفرغ الحقول بعد الحفظ

        //        return View(); // يرجع لنفس الصفحة
        //    }

        //    Console.WriteLine("❌ ModelState غير صالح");
        //    return View(model);
        //}



        [HttpGet]
        public IActionResult Track(string transactionNumber, string status, string classification, string ministryOrCompany, string ImportanceClassification, string instraction)
        {

            //var query = _context.Documents.AsQueryable();

            var query = _context.Documents
                        .Include(d => d.DocumentMinistries)
                        .AsQueryable();

            if (!string.IsNullOrEmpty(transactionNumber))
                query = query.Where(d => d.TransactionNumber.Contains(transactionNumber));

            if (!string.IsNullOrEmpty(status))
                query = query.Where(d => d.Status == status);

            if (!string.IsNullOrEmpty(classification))
                query = query.Where(d => d.Classification == classification);

            if (!string.IsNullOrEmpty(ImportanceClassification))
                query = query.Where(d => d.ImportanceClassification == ImportanceClassification);

            if (!string.IsNullOrEmpty(instraction))
                query = query.Where(d => d.Instraction == instraction);

            if (!string.IsNullOrEmpty(ministryOrCompany))
                query = query.Where(d => d.FromMinistryOrCompany == ministryOrCompany);


            ViewBag.TotalDocuments = query.Count();

            // Dropdowns from database
            ViewBag.Classifications = _context.Classification.OrderBy(c => c.Name).Select(c => c.Name).ToList();
            ViewBag.ImportanceClassifications = _context.ImportanceClassification.OrderBy(ic => ic.Name).Select(ic => ic.Name).ToList();
            ViewBag.Instractions = _context.Instractions.OrderBy(i => i.Name).Select(i => i.Name).ToList();
            ViewBag.Ministries = _context.Ministries.OrderBy(m => m.Name).Select(m => m.Name).ToList();

            // Result count
            ViewBag.ResultCount = query.Count();

            var results = query.ToList();
            return View(results);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateNote(int id, string notes, string status)
        {
            var doc = _context.Documents
                .Include(d => d.Comments) // load existing notes
                .FirstOrDefault(d => d.Id == id);

            if (doc == null)
            {
                TempData["ErrorMessage"] = "الوثيقة غير موجودة ❌";
                return RedirectToAction("Track");
            }

            bool updated = false;

            // ✅ Update status if it changed
            if (!string.IsNullOrWhiteSpace(status) && doc.Status != status)
            {
                doc.Status = status;
                updated = true;
            }

            // ✅ Add a new comment if provided
            if (!string.IsNullOrWhiteSpace(notes))
            {
                var currentUserName = User.Identity?.Name;
                var currentUser = _context.Users.FirstOrDefault(u => u.Username == currentUserName);

                var comment = new Comments
                {
                    DocumentId = doc.Id,
                    Notes = notes,
                    Date = DateTime.Now,
                    UserId = currentUser?.Id // save which user wrote this
                };

                _context.Comments.Add(comment);
                updated = true;
            }

            if (updated)
            {
                _context.SaveChanges();
                TempData["SuccessMessage"] = "تم حفظ الملاحظات والحالة بنجاح ✅";
            }
            else
            {
                TempData["InfoMessage"] = "لم يتم إجراء أي تغييرات ⚠️";
            }

            return RedirectToAction("Track");
        }


        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult UpdateNote(int id, string notes, string status)
        //{
        //    var doc = _context.Documents.FirstOrDefault(d => d.Id == id);
        //    if (doc != null)
        //    {
        //        doc.Comments = notes;
        //        doc.Status = status;
        //        _context.SaveChanges();
        //        TempData["SuccessMessage"] = "تم حفظ الملاحظات والحالة بنجاح ✅";
        //    }

        //    return RedirectToAction("Track");
        //}


        [HttpPost]
        public IActionResult SendNotification(int DocumentId, string RecipientEmail, string Message)
        {
            // مثال: إرسال بريد إلكتروني
            // يمكنك استخدام SMTP أو أي خدمة خارجية
            Console.WriteLine($"Send to: {RecipientEmail}, For Document ID: {DocumentId}, Message: {Message}");

            TempData["SuccessMessage"] = "تم إرسال الإشعار بنجاح!";
            return RedirectToAction("Track");
        }


        public IActionResult ExportToPdf(string transactionNumber, string status, string classification, string ministryOrCompany)
        {
            var query = _context.Documents.AsQueryable();

            if (!string.IsNullOrEmpty(transactionNumber))
                query = query.Where(d => d.TransactionNumber.Contains(transactionNumber));

            if (!string.IsNullOrEmpty(status))
                query = query.Where(d => d.Status == status);

            if (!string.IsNullOrEmpty(classification))
                query = query.Where(d => d.Classification == classification);

            if (!string.IsNullOrEmpty(ministryOrCompany))
                query = query.Where(d => d.FromMinistryOrCompany == ministryOrCompany);

            var results = query.ToList();

            return new ViewAsPdf("TrackPdf", results)
            {
                FileName = "DocumentsReport.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4
            };

        }

        public IActionResult Details(int id)
        {
            var document = _context.Documents
                    .Include(d => d.Comments) // document-level comments
                    .Include(d => d.DocumentMinistries)
                    .ThenInclude(dm => dm.Comments) // comments per ministry
                    .ThenInclude(c => c.User) // comment author
                    .SingleOrDefault(d => d.Id == id);

            if (document == null)
                return NotFound();

            return View(document);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddNote(int documentId, int? documentMinistryId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                TempData["Error"] = "Note cannot be empty.";
                return RedirectToAction("Details", new { id = documentId });
            }

            var currentUserName = User.Identity?.Name;
            var currentUser = _context.Users.FirstOrDefault(u => u.Username == currentUserName);

            var note = new Comments
            {
                DocumentId = documentId,
                DocumentMinistryId = documentMinistryId, // optional link
                Notes = content,
                Date = DateTime.Now,
                UserId = currentUser?.Id
            };

            _context.Comments.Add(note);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Note added successfully ✅";
            return RedirectToAction("Details", new { id = documentId });




        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatusOnly(int documentId, string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return BadRequest("Status cannot be empty.");

            var document = _context.Documents.FirstOrDefault(d => d.Id == documentId);
            if (document == null)
                return NotFound();

            document.Status = status;
            _context.SaveChanges();

            return Ok(new { message = "تم تحديث الحالة بنجاح ✅" });
        }

    }
}
