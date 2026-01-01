using E_LearningV3.Models;
using E_LearningV3.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;

namespace E_LearningV3.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly TestimonialService _testimonialService;
        private readonly IWebHostEnvironment _env;

        public HomeController(ILogger<HomeController> logger, UserManager<User> userManager, SignInManager<User> signInManager, TestimonialService testimonialService, IWebHostEnvironment env)
        {
            _logger = logger;
            _userManager = userManager;
            _signInManager = signInManager;
            _testimonialService = testimonialService;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeViewModel
            {
                Testimonials = _testimonialService.GetAll(),
                Courses = _testimonialService.GetFeaturedCourses()
            };

            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);

                // Check if the user was deleted but the cookie still exists
                if (user == null)
                {
                    // Optional: Sign out the user to clear the stale cookie
                    await _signInManager.SignOutAsync();
                    return View(model);
                }

                if (await _userManager.IsInRoleAsync(user, "Prof"))
                {
                    // Redirect Professors to their Welcome page
                    return RedirectToAction("Welcome", "Prof"); // RedirectToAction is cleaner for MVC
                }
                else if (await _userManager.IsInRoleAsync(user, "Student"))
                {
                    // Redirect Students to their Welcome page
                    return RedirectToAction("Welcome", "Student");
                }
            }
            return View(model);
        }

        public IActionResult Privacy(string lang = "fr")
        {
            // pass language to view via ViewData
            ViewData["Lang"] = string.IsNullOrEmpty(lang) ? "fr" : lang;
            return View();
        }

        [HttpGet]
        public IActionResult DownloadPrivacyPdf(string lang = "fr")
        {
            bool isFr = (lang ?? "fr").ToLower().StartsWith("fr");
            var pdf = GeneratePrivacyPdf(isFr);
            var fileName = isFr ? "privacy-fr.pdf" : "privacy-en.pdf";
            return File(pdf, "application/pdf", fileName);
        }

        [HttpGet]
        public IActionResult DataRequest(string lang = "fr")
        {
            var model = new DataRequestModel { Language = string.IsNullOrEmpty(lang) ? "fr" : lang };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DataRequest(DataRequestModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var folder = Path.Combine(_env.ContentRootPath, "App_Data", "requests");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                var id = Guid.NewGuid().ToString();
                var filePath = Path.Combine(folder, id + ".json");
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(model, options);
                System.IO.File.WriteAllText(filePath, json);

                return RedirectToAction("DataRequestResult", new { id = id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving data request");
                ModelState.AddModelError(string.Empty, "Erreur lors de l'enregistrement de la demande. Veuillez réessayer plus tard.");
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult DataRequestResult(string id)
        {
            ViewData["RequestId"] = id;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private byte[] GeneratePrivacyPdf(bool french)
        {
            var title = french ? "Politique de confidentialité" : "Privacy Policy";
            var intro = french
                ? "Votre vie privée compte pour nous. Nous expliquons ici quelles données nous collectons et pourquoi." 
                : "Your privacy matters to us. This document explains what data we collect and why.";

            var content1 = french ?
                "Nous collectons uniquement les informations nécessaires pour fournir le service (compte, progression, paiements éventuels). Nous ne vendons pas vos données." :
                "We collect only the information necessary to provide the service (account, progress, payments if any). We do not sell your data.";

            var content2 = french ?
                "Droits : vous pouvez demander l'export ou la suppression de vos données via notre formulaire de demande de données." :
                "Rights: you can request export or deletion of your data through our data request form.";

            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);
                    page.PageColor(QuestPDF.Helpers.Colors.White);

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text(title).FontSize(20).SemiBold();
                            col.Item().Text(DateTime.UtcNow.ToString("yyyy-MM-dd")).FontSize(9).FontColor(QuestPDF.Helpers.Colors.Grey.Darken2);
                        });
                    });

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        col.Spacing(8);
                        col.Item().Text(intro).FontSize(12);
                        col.Item().Text(content1).FontSize(11);
                        col.Item().Text(content2).FontSize(11);

                        col.Item().Text(french ? "Contact: privacy@e-learning.local" : "Contact: privacy@e-learning.local").FontSize(10).FontColor(QuestPDF.Helpers.Colors.Grey.Darken1);
                    });

                    page.Footer().AlignRight().Text("E_Learning — www.e-learning.local").FontSize(9).FontColor(QuestPDF.Helpers.Colors.Grey.Lighten1);
                });
            });

            var bytes = doc.GeneratePdf();
            return bytes;
        }
    }
}
