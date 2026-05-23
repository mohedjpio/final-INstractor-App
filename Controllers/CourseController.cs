using InstructorApp.Data;
using InstructorApp.Models;
using InstructorApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InstructorApp.Controllers
{
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CourseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ── GET: /Course ─────────────────────────────────────────────────────
        public async Task<IActionResult> Index(string? search)
        {
            ViewData["CurrentSearch"] = search;

            var query = _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Instructors)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var lower = search.Trim().ToLower();
                query = query.Where(c => c.Name.ToLower().Contains(lower));
            }

            var vm = await query
                .OrderBy(c => c.Name)
                .Select(c => new CourseIndexVM
                {
                    Id              = c.Id,
                    Name            = c.Name,
                    Degree          = c.Degree,
                    MinDegree       = c.MinDegree,
                    Hrs             = c.Hrs,
                    DepartmentName  = c.Department.Name,
                    InstructorCount = c.Instructors.Count
                })
                .ToListAsync();

            return View(vm);
        }

        // ── GET: /Course/Detail/5 ────────────────────────────────────────────
        public async Task<IActionResult> Detail(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Instructors)
                .Include(c => c.CrsResults)
                    .ThenInclude(r => r.Trainee)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null) return NotFound();

            var vm = new CourseDetailVM
            {
                Id             = course.Id,
                Name           = course.Name,
                Degree         = course.Degree,
                MinDegree      = course.MinDegree,
                Hrs            = course.Hrs,
                DepartmentName = course.Department.Name,
                InstructorNames = course.Instructors.Select(i => i.Name).ToList(),
                Results         = course.CrsResults
                    .Select(r => (r.Trainee.Name, r.Degree ?? "—"))
                    .ToList()
            };

            return View(vm);
        }

        // ── GET: /Course/Create ──────────────────────────────────────────────
        public async Task<IActionResult> Create()
        {
            var vm = new CourseFormVM
            {
                AvailableDepartments = new SelectList(
                    await _context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name"),
                AvailableInstructors = new MultiSelectList(
                    await _context.Instructors.OrderBy(i => i.Name).ToListAsync(), "Id", "Name")
            };
            return View(vm);
        }

        // ── POST: /Course/Create ─────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseFormVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AvailableDepartments = new SelectList(
                    await _context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", vm.DeptId);
                vm.AvailableInstructors = new MultiSelectList(
                    await _context.Instructors.OrderBy(i => i.Name).ToListAsync(), "Id", "Name", vm.SelectedInstructorIds);
                return View(vm);
            }

            var instructors = await _context.Instructors
                .Where(i => vm.SelectedInstructorIds.Contains(i.Id)).ToListAsync();

            var course = new Course
            {
                Name      = vm.Name.Trim(),
                Degree    = string.IsNullOrWhiteSpace(vm.Degree) ? null : vm.Degree.Trim(),
                MinDegree = vm.MinDegree,
                Hrs       = vm.Hrs,
                DeptId    = vm.DeptId,
                Instructors = instructors
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Course \"{course.Name}\" created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ── GET: /Course/Edit/5 ──────────────────────────────────────────────
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Instructors)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null) return NotFound();

            var vm = new CourseFormVM
            {
                Id                   = course.Id,
                Name                 = course.Name,
                Degree               = course.Degree,
                MinDegree            = course.MinDegree,
                Hrs                  = course.Hrs,
                DeptId               = course.DeptId,
                SelectedInstructorIds = course.Instructors.Select(i => i.Id).ToList(),
                AvailableDepartments = new SelectList(
                    await _context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", course.DeptId),
                AvailableInstructors = new MultiSelectList(
                    await _context.Instructors.OrderBy(i => i.Name).ToListAsync(), "Id", "Name",
                    course.Instructors.Select(i => i.Id))
            };

            return View(vm);
        }

        // ── POST: /Course/Edit/5 ─────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CourseFormVM vm)
        {
            if (id != vm.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                vm.AvailableDepartments = new SelectList(
                    await _context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", vm.DeptId);
                vm.AvailableInstructors = new MultiSelectList(
                    await _context.Instructors.OrderBy(i => i.Name).ToListAsync(), "Id", "Name", vm.SelectedInstructorIds);
                return View(vm);
            }

            var course = await _context.Courses
                .Include(c => c.Instructors)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null) return NotFound();

            course.Name      = vm.Name.Trim();
            course.Degree    = string.IsNullOrWhiteSpace(vm.Degree) ? null : vm.Degree.Trim();
            course.MinDegree = vm.MinDegree;
            course.Hrs       = vm.Hrs;
            course.DeptId    = vm.DeptId;

            var newInstructors = await _context.Instructors
                .Where(i => vm.SelectedInstructorIds.Contains(i.Id)).ToListAsync();
            course.Instructors.Clear();
            foreach (var inst in newInstructors)
                course.Instructors.Add(inst);

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Course \"{course.Name}\" updated successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
