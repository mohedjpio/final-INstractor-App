using InstructorApp.Data;
using InstructorApp.Models;
using InstructorApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InstructorApp.Controllers
{
    public class InstructorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InstructorController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ── GET: /Instructor?search=…  ────────────────────────────────────────
        public async Task<IActionResult> Index(string? search)
        {
            ViewData["CurrentSearch"] = search;

            var query = _context.Instructors
                .Include(i => i.TaughtCourses)
                .Include(i => i.Departments)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var lower = search.Trim().ToLower();
                query = query.Where(i => i.Name.ToLower().Contains(lower));
            }

            var vm = await query
                .OrderBy(i => i.Name)
                .Select(i => new InstructorIndexVM
                {
                    Id              = i.Id,
                    Name            = i.Name,
                    Salary          = i.Salary,
                    Address         = i.Address,
                    Imag            = i.Imag,
                    DepartmentNames = i.Departments.Any()
                        ? string.Join(", ", i.Departments.Select(d => d.Name))
                        : "—",
                    CourseNames     = i.TaughtCourses.Any()
                        ? string.Join(", ", i.TaughtCourses.Select(c => c.Name))
                        : "—"
                })
                .ToListAsync();

            return View(vm);
        }

        // ── GET: /Instructor/Detail/5  ────────────────────────────────────────
        public async Task<IActionResult> Detail(int id)
        {
            var instructor = await _context.Instructors
                .Include(i => i.Departments)
                .Include(i => i.TaughtCourses)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
                return NotFound();

            var vm = new InstructorDetailVM
            {
                Id              = instructor.Id,
                Name            = instructor.Name,
                Salary          = instructor.Salary,
                Address         = instructor.Address,
                Imag            = instructor.Imag,
                DepartmentNames = instructor.Departments.Select(d => d.Name).ToList(),
                CourseNames     = instructor.TaughtCourses.Select(c => c.Name).ToList()
            };

            return View(vm);
        }

        // ── GET: /Instructor/Create  ──────────────────────────────────────────
        public async Task<IActionResult> Create()
        {
            var vm = new InstructorCreateVM
            {
                AvailableDepartments = new MultiSelectList(
                    await _context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name"),
                AvailableCourses = new MultiSelectList(
                    await _context.Courses.OrderBy(c => c.Name).ToListAsync(), "Id", "Name")
            };
            return View(vm);
        }

        // ── POST: /Instructor/Create  ─────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InstructorCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AvailableDepartments = new MultiSelectList(
                    await _context.Departments.OrderBy(d => d.Name).ToListAsync(),
                    "Id", "Name", vm.SelectedDepartmentIds);
                vm.AvailableCourses = new MultiSelectList(
                    await _context.Courses.OrderBy(c => c.Name).ToListAsync(),
                    "Id", "Name", vm.SelectedCourseIds);
                return View(vm);
            }

            var departments = await _context.Departments
                .Where(d => vm.SelectedDepartmentIds.Contains(d.Id)).ToListAsync();
            var courses = await _context.Courses
                .Where(c => vm.SelectedCourseIds.Contains(c.Id)).ToListAsync();

            var instructor = new Instructor
            {
                Name          = vm.Name.Trim(),
                Imag          = string.IsNullOrWhiteSpace(vm.Imag) ? null : vm.Imag.Trim(),
                Salary        = vm.Salary,
                Address       = string.IsNullOrWhiteSpace(vm.Address) ? null : vm.Address.Trim(),
                Departments   = departments,
                TaughtCourses = courses
            };

            _context.Instructors.Add(instructor);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Instructor \"{instructor.Name}\" created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ── GET: /Instructor/Edit/5  ──────────────────────────────────────────
        public async Task<IActionResult> Edit(int id)
        {
            var instructor = await _context.Instructors
                .Include(i => i.Departments)
                .Include(i => i.TaughtCourses)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
                return NotFound();

            var vm = new InstructorEditVM
            {
                Id                   = instructor.Id,
                Name                 = instructor.Name,
                Imag                 = instructor.Imag,
                Salary               = instructor.Salary,
                Address              = instructor.Address,
                SelectedDepartmentIds = instructor.Departments.Select(d => d.Id).ToList(),
                SelectedCourseIds    = instructor.TaughtCourses.Select(c => c.Id).ToList(),
                AvailableDepartments = new MultiSelectList(
                    await _context.Departments.OrderBy(d => d.Name).ToListAsync(),
                    "Id", "Name", instructor.Departments.Select(d => d.Id)),
                AvailableCourses     = new MultiSelectList(
                    await _context.Courses.OrderBy(c => c.Name).ToListAsync(),
                    "Id", "Name", instructor.TaughtCourses.Select(c => c.Id))
            };

            return View(vm);
        }

        // ── POST: /Instructor/Edit/5  ─────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, InstructorEditVM vm)
        {
            if (id != vm.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                vm.AvailableDepartments = new MultiSelectList(
                    await _context.Departments.OrderBy(d => d.Name).ToListAsync(),
                    "Id", "Name", vm.SelectedDepartmentIds);
                vm.AvailableCourses = new MultiSelectList(
                    await _context.Courses.OrderBy(c => c.Name).ToListAsync(),
                    "Id", "Name", vm.SelectedCourseIds);
                return View(vm);
            }

            // Load instructor with existing relationships
            var instructor = await _context.Instructors
                .Include(i => i.Departments)
                .Include(i => i.TaughtCourses)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
                return NotFound();

            // Update scalar fields
            instructor.Name    = vm.Name.Trim();
            instructor.Imag    = string.IsNullOrWhiteSpace(vm.Imag) ? null : vm.Imag.Trim();
            instructor.Salary  = vm.Salary;
            instructor.Address = string.IsNullOrWhiteSpace(vm.Address) ? null : vm.Address.Trim();

            // Update many-to-many: Departments
            var newDepartments = await _context.Departments
                .Where(d => vm.SelectedDepartmentIds.Contains(d.Id)).ToListAsync();
            instructor.Departments.Clear();
            foreach (var dept in newDepartments)
                instructor.Departments.Add(dept);

            // Update many-to-many: Courses
            var newCourses = await _context.Courses
                .Where(c => vm.SelectedCourseIds.Contains(c.Id)).ToListAsync();
            instructor.TaughtCourses.Clear();
            foreach (var course in newCourses)
                instructor.TaughtCourses.Add(course);

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Instructor \"{instructor.Name}\" updated successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
