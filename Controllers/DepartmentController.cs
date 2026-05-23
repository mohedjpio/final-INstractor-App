using InstructorApp.Data;
using InstructorApp.Models;
using InstructorApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InstructorApp.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ── GET: /Department ─────────────────────────────────────────────────
        public async Task<IActionResult> Index(string? search)
        {
            ViewData["CurrentSearch"] = search;

            var query = _context.Departments
                .Include(d => d.Instructors)
                .Include(d => d.Trainees)
                .Include(d => d.Courses)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var lower = search.Trim().ToLower();
                query = query.Where(d => d.Name.ToLower().Contains(lower)
                                      || (d.Manager != null && d.Manager.ToLower().Contains(lower)));
            }

            var vm = await query
                .OrderBy(d => d.Name)
                .Select(d => new DepartmentIndexVM
                {
                    Id              = d.Id,
                    Name            = d.Name,
                    Manager         = d.Manager,
                    InstructorCount = d.Instructors.Count,
                    TraineeCount    = d.Trainees.Count,
                    CourseCount     = d.Courses.Count
                })
                .ToListAsync();

            return View(vm);
        }

        // ── GET: /Department/Detail/5 ─────────────────────────────────────────
        public async Task<IActionResult> Detail(int id)
        {
            var dept = await _context.Departments
                .Include(d => d.Instructors)
                .Include(d => d.Trainees)
                .Include(d => d.Courses)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (dept == null) return NotFound();

            var vm = new DepartmentDetailVM
            {
                Id              = dept.Id,
                Name            = dept.Name,
                Manager         = dept.Manager,
                InstructorNames = dept.Instructors.Select(i => i.Name).ToList(),
                TraineeNames    = dept.Trainees.Select(t => t.Name).ToList(),
                CourseNames     = dept.Courses.Select(c => c.Name).ToList()
            };

            return View(vm);
        }

        // ── GET: /Department/Create ───────────────────────────────────────────
        public IActionResult Create()
        {
            return View(new DepartmentFormVM());
        }

        // ── POST: /Department/Create ──────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DepartmentFormVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var dept = new Department
            {
                Name    = vm.Name.Trim(),
                Manager = string.IsNullOrWhiteSpace(vm.Manager) ? null : vm.Manager.Trim()
            };

            _context.Departments.Add(dept);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Department \"{dept.Name}\" created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ── GET: /Department/Edit/5 ───────────────────────────────────────────
        public async Task<IActionResult> Edit(int id)
        {
            var dept = await _context.Departments.FindAsync(id);
            if (dept == null) return NotFound();

            var vm = new DepartmentFormVM
            {
                Id      = dept.Id,
                Name    = dept.Name,
                Manager = dept.Manager
            };

            return View(vm);
        }

        // ── POST: /Department/Edit/5 ──────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DepartmentFormVM vm)
        {
            if (id != vm.Id) return BadRequest();

            if (!ModelState.IsValid)
                return View(vm);

            var dept = await _context.Departments.FindAsync(id);
            if (dept == null) return NotFound();

            dept.Name    = vm.Name.Trim();
            dept.Manager = string.IsNullOrWhiteSpace(vm.Manager) ? null : vm.Manager.Trim();

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Department \"{dept.Name}\" updated successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
