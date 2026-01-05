using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_LearningV3;
using E_LearningV3.Models;
using Microsoft.AspNetCore.Hosting;

namespace E_LearningV3.Controllers
{
    public class ContentsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ContentsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Contents
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Contents.Include(c => c.Chapter);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Contents/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var content = await _context.Contents
                .Include(c => c.Chapter)
                .FirstOrDefaultAsync(m => m.ContentId == id);
            if (content == null)
            {
                return NotFound();
            }

            return View(content);
        }

        // GET: Contents/Create
        public async Task<IActionResult> Create(int chapId)
        {
            var chapter = await _context.Chapters.FindAsync(chapId);
            if (chapter == null)
            {
                return NotFound();
            }

            var content = new Content
            {
                ChapId = chapId // set the ChapId here
            };
            ViewData["TypeList"] = new SelectList(Enum.GetValues(typeof(E_LearningV3.Models.Content.ContentType)));
            ViewData["CourseId"] = chapter.CourseId;

            return View(content);
        }

        // POST: Contents/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ContentId,Type,ContentLink,ChapId")] Content content, IFormFile? pdfFile)
        {
            if (ModelState.IsValid)
            {
                // Handle PDF file upload
                if (pdfFile != null && pdfFile.Length > 0 && content.Type == E_LearningV3.Models.Content.ContentType.Pdf)
                {
                    var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "docs");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var fileName = pdfFile.FileName;
                    // If the file is js-intro.pdf, use that name, otherwise generate unique name
                    if (fileName == "js-intro.pdf")
                    {
                        var filePath = Path.Combine(uploadsFolder, "js-intro.pdf");
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await pdfFile.CopyToAsync(stream);
                        }
                        content.ContentLink = "/uploads/docs/js-intro.pdf";
                    }
                    else
                    {
                        var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(fileName);
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await pdfFile.CopyToAsync(stream);
                        }
                        content.ContentLink = $"/uploads/docs/{uniqueFileName}";
                    }
                }
                // If ContentLink is provided and it's a PDF path, use it directly
                else if (!string.IsNullOrEmpty(content.ContentLink) && content.Type == E_LearningV3.Models.Content.ContentType.Pdf)
                {
                    // If it's already a path like /uploads/docs/js-intro.pdf, keep it
                    if (!content.ContentLink.StartsWith("/"))
                    {
                        content.ContentLink = "/uploads/docs/" + content.ContentLink;
                    }
                }

                _context.Add(content);
                await _context.SaveChangesAsync();
                return RedirectToAction("Edit", "Courses", new { id = (await _context.Chapters.FindAsync(content.ChapId))?.CourseId });
            }
            ViewData["TypeList"] = new SelectList(Enum.GetValues(typeof(E_LearningV3.Models.Content.ContentType)));
            return View(content);
        }
        public string ConvertToEmbed(string url)
        {
            if (url.Contains("watch?v="))
            {
                return url.Replace("watch?v=", "embed/");
            }
            return url;
        }
        // GET: Contents/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var content = await _context.Contents.FindAsync(id);
            if (content == null)
            {
                return NotFound();
            }
            ViewData["TypeList"] = new SelectList(Enum.GetValues(typeof(E_LearningV3.Models.Content.ContentType)), content.Type);
            return View(content);
        }

        // POST: Contents/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ContentId,Type,ContentLink,ChapId")] Content content)
        {
            if (id != content.ContentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(content);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContentExists(content.ContentId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Edit", "Chapters", new { id = content.ChapId });
            }
            ViewData["ChapId"] = new SelectList(
       _context.Chapters.Where(c => c.ChapId == content.ChapId),
       "ChapId", "Title", content.ChapId);

            ViewData["TypeList"] = new SelectList(Enum.GetValues(typeof(E_LearningV3.Models.Content.ContentType)), content.Type);

            return View(content);
        }

        // GET: Contents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var content = await _context.Contents
                .Include(c => c.Chapter)
                .FirstOrDefaultAsync(m => m.ContentId == id);
            if (content == null)
            {
                return NotFound();
            }

            return View(content);
        }

        // POST: Contents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var content = await _context.Contents.FindAsync(id);
            if (content != null)
            {
                _context.Contents.Remove(content);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Edit", "Chapters", new { id = content?.ChapId });
        }

        private bool ContentExists(int id)
        {
            return _context.Contents.Any(e => e.ContentId == id);
        }
    }
}
