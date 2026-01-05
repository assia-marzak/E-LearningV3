using E_LearningV3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_LearningV3.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly AppDbContext _context;
        public StudentController(UserManager<User> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Welcome()
        {
            // 1. Get the current user
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser != null)
            {
                ViewData["DisplayName"] = currentUser.FullName;
            }
            else
            {
                ViewData["DisplayName"] = "Student";
            }

            // 2. Get StudentId from claims
            var studentClaim = User.FindFirst("StudentId")?.Value;
            if (string.IsNullOrEmpty(studentClaim))
                return Forbid();

            int studentId = int.Parse(studentClaim);

            // 3. Get enrolled courses with progress
            var enrollments = await _context.Enrollments
                .Where(e => e.StudentId == studentId)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Professor)
                        .ThenInclude(p => p.User)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Chapters)
                .Include(e => e.Student)
                    .ThenInclude(s => s.Scores)
                        .ThenInclude(sc => sc.Quiz)
                            .ThenInclude(q => q.Chapter)
                .OrderByDescending(e => e.EnrollmentDate)
                .ToListAsync();

            var enrolledCourseIds = enrollments.Select(e => e.CourseId).ToList();

            // 4. Get recommended courses (not enrolled, ordered by popularity)
            var recommendedCourses = await _context.Courses
                .Where(c => !enrolledCourseIds.Contains(c.CourseId))
                .Include(c => c.Professor)
                    .ThenInclude(p => p.User)
                .Include(c => c.Enrollments)
                .OrderByDescending(c => c.Enrollments.Count)
                .Take(6)
                .ToListAsync();

            // 5. Get trending courses (most enrollments in last 30 days)
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
            var trendingCourses = await _context.Courses
                .Where(c => !enrolledCourseIds.Contains(c.CourseId))
                .Include(c => c.Professor)
                    .ThenInclude(p => p.User)
                .Include(c => c.Enrollments)
                .ToListAsync();
            
            // Filter and order by recent enrollments
            trendingCourses = trendingCourses
                .Select(c => new
                {
                    Course = c,
                    RecentEnrollments = c.Enrollments?.Count(e => e.EnrollmentDate >= thirtyDaysAgo) ?? 0
                })
                .OrderByDescending(x => x.RecentEnrollments)
                .Take(3)
                .Select(x => x.Course)
                .ToList();

            // 6. Get certificates count
            var certificatesCount = await _context.Certificates
                .Where(c => c.StudentId == studentId)
                .CountAsync();

            // 7. Calculate stats
            var totalEnrollments = enrollments.Count;
            var completedCourses = enrollments.Count(e => e.CompletionStatus == "Completed");
            var totalHours = enrollments.Sum(e => e.Course.Chapters.Count) * 2; // Estimate 2 hours per chapter
            var currentStreak = 0; // TODO: Implement streak calculation

            // 8. Calculate next chapter for each enrolled course
            foreach (var enrollment in enrollments)
            {
                var completedChapters = enrollment.Student.Scores
                    .Where(s => s.Quiz.Chapter.CourseId == enrollment.CourseId)
                    .Select(s => s.Quiz.Chapter.ChapId)
                    .Distinct()
                    .ToList();

                var nextChapter = enrollment.Course.Chapters
                    .Where(ch => !completedChapters.Contains(ch.ChapId))
                    .OrderBy(ch => ch.ChapId)
                    .FirstOrDefault();

                ViewData[$"NextChapter_{enrollment.CourseId}"] = nextChapter;
            }

            ViewData["Enrollments"] = enrollments;
            ViewData["RecommendedCourses"] = recommendedCourses;
            ViewData["TrendingCourses"] = trendingCourses;
            ViewData["TotalEnrollments"] = totalEnrollments;
            ViewData["CompletedCourses"] = completedCourses;
            ViewData["TotalHours"] = totalHours;
            ViewData["CertificatesCount"] = certificatesCount;
            ViewData["CurrentStreak"] = currentStreak;

            return View();
        }
        public async Task<IActionResult> Browse(string? search, string? category, string? level, string? sortBy, int page = 1)
        {
            var coursesQuery = _context.Courses
                .Include(c => c.Professor)
                    .ThenInclude(p => p.User)
                .Include(c => c.Chapters)
                .Include(c => c.Enrollments)
                .AsQueryable();

            // Search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                coursesQuery = coursesQuery.Where(c =>
                    c.CourseName.Contains(search) ||
                    c.Description.Contains(search) ||
                    (c.Professor != null && c.Professor.User != null && c.Professor.User.FullName.Contains(search)));
            }

            // Category filter (simulated based on course name/description)
            if (!string.IsNullOrWhiteSpace(category) && category != "All")
            {
                coursesQuery = coursesQuery.Where(c =>
                    c.CourseName.Contains(category) ||
                    c.Description.Contains(category));
            }

            // Level filter (simulated based on chapters count)
            if (!string.IsNullOrWhiteSpace(level) && level != "All")
            {
                if (level == "Beginner")
                    coursesQuery = coursesQuery.Where(c => c.Chapters.Count <= 5);
                else if (level == "Intermediate")
                    coursesQuery = coursesQuery.Where(c => c.Chapters.Count > 5 && c.Chapters.Count <= 10);
                else if (level == "Advanced")
                    coursesQuery = coursesQuery.Where(c => c.Chapters.Count > 10);
            }

            // Sorting
            switch (sortBy)
            {
                case "popular":
                    coursesQuery = coursesQuery.OrderByDescending(c => c.Enrollments.Count);
                    break;
                case "newest":
                    coursesQuery = coursesQuery.OrderByDescending(c => c.CourseId);
                    break;
                case "rating":
                    // Simulated rating based on enrollments
                    coursesQuery = coursesQuery.OrderByDescending(c => c.Enrollments.Count);
                    break;
                default:
                    coursesQuery = coursesQuery.OrderByDescending(c => c.Enrollments.Count);
                    break;
            }

            // Get enrolled course IDs
            var studentClaim = User.FindFirst("StudentId")?.Value;
            var enrolledIds = new HashSet<int>();

            if (!string.IsNullOrEmpty(studentClaim))
            {
                int studentId = int.Parse(studentClaim);
                var idList = await _context.Enrollments
                    .Where(e => e.StudentId == studentId)
                    .Select(e => e.CourseId)
                    .ToListAsync();
                enrolledIds = new HashSet<int>(idList);
            }

            // Get all courses for display
            var allCourses = await coursesQuery
                .AsNoTracking()
                .ToListAsync();
            
            // Pagination
            var pageSize = 12;
            var totalCourses = allCourses.Count;
            var courses = allCourses.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            // Get featured courses (top 6 by enrollments)
            var featuredCourses = await _context.Courses
                .Include(c => c.Professor)
                    .ThenInclude(p => p.User)
                .Include(c => c.Enrollments)
                .Include(c => c.Chapters)
                .AsNoTracking()
                .ToListAsync();
            
            featuredCourses = featuredCourses
                .OrderByDescending(c => c.Enrollments?.Count ?? 0)
                .Take(6)
                .ToList();

            // Get top instructors (professors with most enrollments)
            var topInstructors = await _context.Professors
                .Include(p => p.User)
                .Include(p => p.Courses)
                    .ThenInclude(c => c.Enrollments)
                .ToListAsync();

            var instructorsWithStats = topInstructors
                .Select(p => new
                {
                    Professor = p,
                    TotalStudents = p.Courses.Sum(c => c.Enrollments.Count),
                    TotalCourses = p.Courses.Count
                })
                .OrderByDescending(x => x.TotalStudents)
                .Take(6)
                .Select(x => x.Professor)
                .ToList();

            // Get recently added courses (by CourseId descending)
            var recentCourses = await _context.Courses
                .Include(c => c.Professor)
                    .ThenInclude(p => p.User)
                .Include(c => c.Enrollments)
                .Include(c => c.Chapters)
                .AsNoTracking()
                .OrderByDescending(c => c.CourseId)
                .Take(6)
                .ToListAsync();

            // Calculate category counts (simulated)
            var categories = new Dictionary<string, int>
            {
                { "Programming", allCourses.Count(c => c.CourseName.Contains("Programming") || c.CourseName.Contains("Code") || c.CourseName.Contains("Developer")) },
                { "Design", allCourses.Count(c => c.CourseName.Contains("Design") || c.CourseName.Contains("UI") || c.CourseName.Contains("UX")) },
                { "Business", allCourses.Count(c => c.CourseName.Contains("Business") || c.CourseName.Contains("Management") || c.CourseName.Contains("Marketing")) },
                { "Data Science", allCourses.Count(c => c.CourseName.Contains("Data") || c.CourseName.Contains("Science") || c.CourseName.Contains("Analytics")) },
                { "Music", allCourses.Count(c => c.CourseName.Contains("Music") || c.CourseName.Contains("Audio")) },
                { "Mobile Dev", allCourses.Count(c => c.CourseName.Contains("Mobile") || c.CourseName.Contains("Android") || c.CourseName.Contains("iOS")) }
            };

            ViewBag.EnrolledCourseIds = enrolledIds;
            ViewBag.FeaturedCourses = featuredCourses;
            ViewBag.TopInstructors = instructorsWithStats;
            ViewBag.RecentCourses = recentCourses;
            ViewBag.Categories = categories;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalCourses / (double)pageSize);
            ViewBag.TotalCourses = totalCourses;
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentCategory = category;
            ViewBag.CurrentLevel = level;
            ViewBag.CurrentSort = sortBy;

            ViewData["Search"] = search;

            return View(courses);
        }
        public async Task<IActionResult> Learn(int id, int? chapterId, int? examId)
        {
            var course = await _context.Courses
                .Include(c => c.Chapters)
                    .ThenInclude(ch => ch.Contents)
                .Include(c => c.Chapters)
                    .ThenInclude(ch => ch.Quizzes)
                .Include(c => c.ExamFinal)
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course == null)
                return NotFound();

            Chapter selectedChapter = null;
            ExamFinal selectedExam = null;

            if (chapterId != null)
            {
                selectedChapter = course.Chapters.FirstOrDefault(c => c.ChapId == chapterId);
            }
            else if (examId != null && course.ExamFinal != null)
            {
                selectedExam = course.ExamFinal;
            }
            ViewBag.SelectedChapter = selectedChapter;
            ViewBag.SelectedExam = selectedExam;

            var studentIdClaim = User.FindFirst("StudentId")?.Value;
            if (string.IsNullOrEmpty(studentIdClaim)) return Forbid();
            int studentId = int.Parse(studentIdClaim);

            bool quizPassed = selectedChapter?.Quizzes.Any(q =>
            _context.Scores.Any(s => s.QuizId == q.QuizId && s.StudentId == studentId && s.ScoreValue >= 50)
            ) ?? false;

            ViewBag.QuizPassed = quizPassed;

            bool finalExamPassed = false;
            if (course.ExamFinal != null)
            {
                finalExamPassed = _context.ExamScores
                    .Any(s => s.ExamFinalId == course.ExamFinal.ExamFinalId
                            && s.StudentId == studentId
                            && s.ScoreValue >= 75);
            }

            ViewBag.FinalExam = course.ExamFinal;
            ViewBag.FinalExamPassed = finalExamPassed;
            ViewBag.FinalExamSelected = selectedExam != null;
            if (finalExamPassed)
            {
                var certificate = await _context.Certificates
                    .FirstOrDefaultAsync(c =>
                        c.StudentId == studentId &&
                        c.CourseId == course.CourseId);

                ViewBag.CertificateId = certificate?.CertificateId;
            }

            return View(course);

        }

        [HttpPost]
        public async Task<IActionResult> CompleteChapter(int courseId, int currentChapterId)
        {
            var studentIdClaim = User.FindFirst("StudentId")?.Value;
            if (string.IsNullOrEmpty(studentIdClaim)) return Forbid();
            int studentId = int.Parse(studentIdClaim);

            // 1. Get the list of Quiz IDs belonging to this chapter
            var quizIds = await _context.Quizzes
                .Where(q => q.ChapId == currentChapterId)
                .Select(q => q.QuizId)
                .ToListAsync();

            // 2. If the chapter has quizzes, check if student passed them
            if (quizIds.Any())
            {
                // Check if student has at least one passing score (e.g., >= 50) for EVERY quiz in the chapter
                foreach (var qId in quizIds)
                {
                    var hasPassed = await _context.Scores
                        .AnyAsync(s => s.StudentId == studentId && s.QuizId == qId && s.ScoreValue >= 50);

                    if (!hasPassed)
                    {
                        TempData["Error"] = "You must pass all chapter quizzes before continuing!";
                        return RedirectToAction("Learn", "Student", new { id = courseId, chapterId = currentChapterId });
                    }
                }
            }

            // 3. Find the Next Chapter based on ID (assuming sequential IDs)
            var nextChapter = await _context.Chapters
                .Where(c => c.CourseId == courseId && c.ChapId > currentChapterId)
                .OrderBy(c => c.ChapId)
                .FirstOrDefaultAsync();

            if (nextChapter != null)
            {
                return RedirectToAction("Learn", "Student", new { id = courseId, chapterId = nextChapter.ChapId });
            }

            // Finished course logic
            TempData["Success"] = "Course Completed!";
            return RedirectToAction("MyEnrollments", "Student");
        }
    }
}
