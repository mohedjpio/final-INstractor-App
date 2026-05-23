using InstructorApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InstructorApp.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DashboardController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            // ── KPI counts ──────────────────────────────────────────────────
            var instructorCount = await _context.Instructors.CountAsync();
            var traineeCount    = await _context.Trainees.CountAsync();
            var courseCount     = await _context.Courses.CountAsync();
            var departmentCount = await _context.Departments.CountAsync();
            var resultCount     = await _context.CrsResults.CountAsync();
            var totalSalary     = await _context.Instructors.SumAsync(i => i.Salary);
            var avgSalary       = instructorCount > 0
                                  ? await _context.Instructors.AverageAsync(i => i.Salary)
                                  : 0;

            // ── Top courses by enrolled trainees ────────────────────────────
            var topCourses = await _context.Courses
                .Include(c => c.CrsResults)
                .Include(c => c.Department)
                .OrderByDescending(c => c.CrsResults.Count)
                .Take(5)
                .Select(c => new { c.Id, c.Name, DeptName = c.Department.Name, Count = c.CrsResults.Count, c.Hrs })
                .ToListAsync();

            // ── Grade distribution ──────────────────────────────────────────
            var gradeGroups = await _context.CrsResults
                .Where(r => r.Degree != null)
                .GroupBy(r => r.Degree!)
                .Select(g => new { Grade = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .ToListAsync();

            // ── Department breakdown ────────────────────────────────────────
            var deptStats = await _context.Departments
                .Include(d => d.Instructors)
                .Include(d => d.Trainees)
                .Include(d => d.Courses)
                .Select(d => new {
                    d.Name,
                    Instructors = d.Instructors.Count,
                    Trainees    = d.Trainees.Count,
                    Courses     = d.Courses.Count
                })
                .ToListAsync();

            // ── Recent trainees ─────────────────────────────────────────────
            var recentTrainees = await _context.Trainees
                .Include(t => t.Department)
                .Take(6)
                .Select(t => new {
                    t.Id, t.Name, t.Grade, t.Address,
                    Dept = t.Department.Name, t.Imag
                })
                .ToListAsync();

            // ── Salary ranges ───────────────────────────────────────────────
            var allSalaries  = await _context.Instructors.Select(i => i.Salary).ToListAsync();
            var salaryRanges = new[] {
                new { Label = "< 8K",    Count = allSalaries.Count(s => s < 8000) },
                new { Label = "8K–12K",  Count = allSalaries.Count(s => s >= 8000 && s < 12000) },
                new { Label = "12K–18K", Count = allSalaries.Count(s => s >= 12000 && s < 18000) },
                new { Label = "> 18K",   Count = allSalaries.Count(s => s >= 18000) }
            };

            ViewBag.InstructorCount = instructorCount;
            ViewBag.TraineeCount    = traineeCount;
            ViewBag.CourseCount     = courseCount;
            ViewBag.DepartmentCount = departmentCount;
            ViewBag.ResultCount     = resultCount;
            ViewBag.TotalSalary     = totalSalary;
            ViewBag.AvgSalary       = Math.Round(avgSalary, 0);

            ViewBag.TopCourseNames  = System.Text.Json.JsonSerializer.Serialize(topCourses.Select(c => c.Name).ToArray());
            ViewBag.TopCourseCounts = System.Text.Json.JsonSerializer.Serialize(topCourses.Select(c => c.Count).ToArray());

            ViewBag.GradeLabels     = System.Text.Json.JsonSerializer.Serialize(gradeGroups.Select(g => g.Grade).ToArray());
            ViewBag.GradeCounts     = System.Text.Json.JsonSerializer.Serialize(gradeGroups.Select(g => g.Count).ToArray());

            ViewBag.DeptNames       = System.Text.Json.JsonSerializer.Serialize(deptStats.Select(d => d.Name).ToArray());
            ViewBag.DeptInstructors = System.Text.Json.JsonSerializer.Serialize(deptStats.Select(d => d.Instructors).ToArray());
            ViewBag.DeptTrainees    = System.Text.Json.JsonSerializer.Serialize(deptStats.Select(d => d.Trainees).ToArray());
            ViewBag.DeptCourses     = System.Text.Json.JsonSerializer.Serialize(deptStats.Select(d => d.Courses).ToArray());

            ViewBag.SalaryLabels    = System.Text.Json.JsonSerializer.Serialize(salaryRanges.Select(s => s.Label).ToArray());
            ViewBag.SalaryCounts    = System.Text.Json.JsonSerializer.Serialize(salaryRanges.Select(s => s.Count).ToArray());

            ViewBag.RecentTrainees  = recentTrainees;

            return View();
        }
    }
}
