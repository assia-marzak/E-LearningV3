using E_LearningV3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace E_LearningV3.Controllers
{
    [Authorize(Roles = "Prof")]
    public class ProfController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly AppDbContext _context;
        public ProfController(UserManager<User> userManager,AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }
        public async Task<IActionResult> Welcome()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUser = await _userManager.GetUserAsync(User);

            var latestEnrollment = await _context.Enrollments
                .Include(e => e.Course)
                .Include(e => e.Student)
                .ThenInclude(s => s.User)
                .Where(e => e.Course.Professor.UserId == userId)
                .OrderByDescending(e => e.EnrollmentDate) 
                .AsNoTracking()
                .FirstOrDefaultAsync();

            ViewData["DisplayName"] = currentUser?.FullName ?? "Professor";

            // Pass the enrollment to the view via ViewData or a ViewModel
            ViewData["LatestEnrollment"] = latestEnrollment;

            return View();
        }

        public async Task<IActionResult> MyCourses()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var courses = await _context.Courses
                .Where(c => c.Professor.UserId == userId)
                .AsNoTracking()
                .ToListAsync();
            return View(courses);
        }

        public async Task<IActionResult> MyEnrollments()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Get all enrollments with related data
            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                    .ThenInclude(s => s.User)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Professor)
                .Include(e => e.Student)
                    .ThenInclude(s => s.Scores)
                        .ThenInclude(sc => sc.Quiz)
                .Where(e => e.Course.Professor.UserId == userId)
                .OrderByDescending(e => e.EnrollmentDate)
                .AsNoTracking()
                .ToListAsync();

            // Get courses for filter dropdown
            var courses = await _context.Courses
                .Include(c => c.Professor)
                .Where(c => c.Professor.UserId == userId)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Courses = courses;
            ViewBag.Enrollments = enrollments;

            return View(enrollments);
        }

        [HttpGet]
        public async Task<IActionResult> GetStudentDetails(int studentId, int courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Verify the course belongs to the professor
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == courseId && c.Professor.UserId == userId);

            if (course == null)
                return NotFound();

            var enrollment = await _context.Enrollments
                .Include(e => e.Student)
                    .ThenInclude(s => s.User)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Chapters)
                .Include(e => e.Student)
                    .ThenInclude(s => s.Scores)
                        .ThenInclude(sc => sc.Quiz)
                            .ThenInclude(q => q.Chapter)
                .FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);

            if (enrollment == null)
                return NotFound();

            // Calculate chapter progress
            var totalChapters = enrollment.Course.Chapters.Count;
            var completedChapters = enrollment.Student.Scores
                .Where(s => s.Quiz.Chapter.CourseId == courseId)
                .Select(s => s.Quiz.Chapter.ChapId)
                .Distinct()
                .Count();

            var result = new
            {
                student = new
                {
                    id = enrollment.Student.StudentId,
                    name = enrollment.Student.User.FullName,
                    email = enrollment.Student.User.Email,
                    avatar = $"https://i.pravatar.cc/150?img={enrollment.Student.StudentId}"
                },
                enrollment = new
                {
                    enrollmentDate = enrollment.EnrollmentDate.ToString("yyyy-MM-dd"),
                    progress = enrollment.ProgressPercentage,
                    status = enrollment.CompletionStatus
                },
                course = new
                {
                    id = enrollment.Course.CourseId,
                    name = enrollment.Course.CourseName
                },
                chapters = enrollment.Course.Chapters.Select(ch => new
                {
                    id = ch.ChapId,
                    title = ch.Title,
                    completed = enrollment.Student.Scores.Any(s => s.Quiz.Chapter.ChapId == ch.ChapId)
                }).ToList(),
                quizScores = enrollment.Student.Scores
                    .Where(s => s.Quiz.Chapter.CourseId == courseId)
                    .Select(s => new
                    {
                        quizTitle = s.Quiz.Title,
                        chapterTitle = s.Quiz.Chapter.Title,
                        score = s.ScoreValue,
                        passedAt = s.PassedAt.ToString("yyyy-MM-dd HH:mm")
                    }).ToList(),
                totalChapters = totalChapters,
                completedChapters = completedChapters
            };

            return Json(result);
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
