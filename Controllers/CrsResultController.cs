using InstructorApp.Data;
using InstructorApp.Models;
using InstructorApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InstructorApp.Controllers
{
    public class CrsResultController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CrsResultController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ── GET: /CrsResult ──────────────────────────────────────────────────
        public async Task<IActionResult> Index(string? search)
        {
            ViewData["CurrentSearch"] = search;

            var query = _context.CrsResults
                .Include(r => r.Course)
                .Include(r => r.Trainee)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var lower = search.Trim().ToLower();
                query = query.Where(r =>
                    r.Course.Name.ToLower().Contains(lower) ||
                    r.Trainee.Name.ToLower().Contains(lower) ||
                    (r.Degree != null && r.Degree.ToLower().Contains(lower)));
            }

            var vm = await query
                .OrderBy(r => r.Course.Name)
                .Select(r => new CrsResultIndexVM
                {
                    Id          = r.Id,
                    Degree      = r.Degree,
                    CourseName  = r.Course.Name,
                    TraineeName = r.Trainee.Name
                })
                .ToListAsync();

            return View(vm);
        }

        // ── GET: /CrsResult/Detail/5 ─────────────────────────────────────────
        public async Task<IActionResult> Detail(int id)
        {
            var result = await _context.CrsResults
                .Include(r => r.Course)
                    .ThenInclude(c => c.Department)
                .Include(r => r.Trainee)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (result == null) return NotFound();

            var vm = new CrsResultDetailVM
            {
                Id             = result.Id,
                Degree         = result.Degree,
                CourseName     = result.Course.Name,
                TraineeName    = result.Trainee.Name,
                TraineeGrade   = result.Trainee.Grade,
                DepartmentName = result.Course.Department.Name
            };

            return View(vm);
        }

        // ── GET: /CrsResult/Create ───────────────────────────────────────────
        public async Task<IActionResult> Create()
        {
            var vm = new CrsResultFormVM
            {
                AvailableCourses  = new SelectList(
                    await _context.Courses.OrderBy(c => c.Name).ToListAsync(), "Id", "Name"),
                AvailableTrainees = new SelectList(
                    await _context.Trainees.OrderBy(t => t.Name).ToListAsync(), "Id", "Name")
            };
            return View(vm);
        }

        // ── POST: /CrsResult/Create ──────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CrsResultFormVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AvailableCourses  = new SelectList(
                    await _context.Courses.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", vm.CrsId);
                vm.AvailableTrainees = new SelectList(
                    await _context.Trainees.OrderBy(t => t.Name).ToListAsync(), "Id", "Name", vm.TraineeId);
                return View(vm);
            }

            var result = new CrsResult
            {
                Degree    = string.IsNullOrWhiteSpace(vm.Degree) ? null : vm.Degree.Trim(),
                CrsId     = vm.CrsId,
                TraineeId = vm.TraineeId
            };

            _context.CrsResults.Add(result);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Course result added successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ── GET: /CrsResult/Edit/5 ───────────────────────────────────────────
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _context.CrsResults.FindAsync(id);
            if (result == null) return NotFound();

            var vm = new CrsResultFormVM
            {
                Id        = result.Id,
                Degree    = result.Degree,
                CrsId     = result.CrsId,
                TraineeId = result.TraineeId,
                AvailableCourses  = new SelectList(
                    await _context.Courses.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", result.CrsId),
                AvailableTrainees = new SelectList(
                    await _context.Trainees.OrderBy(t => t.Name).ToListAsync(), "Id", "Name", result.TraineeId)
            };

            return View(vm);
        }

        // ── POST: /CrsResult/Edit/5 ──────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CrsResultFormVM vm)
        {
            if (id != vm.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                vm.AvailableCourses  = new SelectList(
                    await _context.Courses.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", vm.CrsId);
                vm.AvailableTrainees = new SelectList(
                    await _context.Trainees.OrderBy(t => t.Name).ToListAsync(), "Id", "Name", vm.TraineeId);
                return View(vm);
            }

            var result = await _context.CrsResults.FindAsync(id);
            if (result == null) return NotFound();

            result.Degree    = string.IsNullOrWhiteSpace(vm.Degree) ? null : vm.Degree.Trim();
            result.CrsId     = vm.CrsId;
            result.TraineeId = vm.TraineeId;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Course result updated successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
