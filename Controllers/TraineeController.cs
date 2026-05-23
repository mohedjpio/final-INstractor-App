using InstructorApp.Data;
using InstructorApp.Models;
using InstructorApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InstructorApp.Controllers
{
    public class TraineeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TraineeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ── GET: /Trainee ────────────────────────────────────────────────────
        public async Task<IActionResult> Index(string? search)
        {
            ViewData["CurrentSearch"] = search;

            var query = _context.Trainees
                .Include(t => t.Department)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var lower = search.Trim().ToLower();
                query = query.Where(t => t.Name.ToLower().Contains(lower)
                                      || (t.Address != null && t.Address.ToLower().Contains(lower)));
            }

            var vm = await query
                .OrderBy(t => t.Name)
                .Select(t => new TraineeIndexVM
                {
                    Id             = t.Id,
                    Name           = t.Name,
                    Imag           = t.Imag,
                    Address        = t.Address,
                    Grade          = t.Grade,
                    DepartmentName = t.Department.Name
                })
                .ToListAsync();

            return View(vm);
        }

        // ── GET: /Trainee/Detail/5 ───────────────────────────────────────────
        public async Task<IActionResult> Detail(int id)
        {
            var trainee = await _context.Trainees
                .Include(t => t.Department)
                .Include(t => t.CrsResults)
                    .ThenInclude(r => r.Course)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trainee == null) return NotFound();

            var vm = new TraineeDetailVM
            {
                Id             = trainee.Id,
                Name           = trainee.Name,
                Imag           = trainee.Imag,
                Address        = trainee.Address,
                Grade          = trainee.Grade,
                DepartmentName = trainee.Department.Name,
                Results        = trainee.CrsResults
                    .Select(r => (r.Course.Name, r.Degree ?? "—"))
                    .ToList()
            };

            return View(vm);
        }

        // ── GET: /Trainee/Create ─────────────────────────────────────────────
        public async Task<IActionResult> Create()
        {
            var vm = new TraineeFormVM
            {
                AvailableDepartments = new SelectList(
                    await _context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name")
            };
            return View(vm);
        }

        // ── POST: /Trainee/Create ────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TraineeFormVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AvailableDepartments = new SelectList(
                    await _context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", vm.DeptId);
                return View(vm);
            }

            var trainee = new Trainee
            {
                Name    = vm.Name.Trim(),
                Imag    = string.IsNullOrWhiteSpace(vm.Imag)    ? null : vm.Imag.Trim(),
                Address = string.IsNullOrWhiteSpace(vm.Address) ? null : vm.Address.Trim(),
                Grade   = string.IsNullOrWhiteSpace(vm.Grade)   ? null : vm.Grade.Trim(),
                DeptId  = vm.DeptId
            };

            _context.Trainees.Add(trainee);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Trainee \"{trainee.Name}\" added successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ── GET: /Trainee/Edit/5 ─────────────────────────────────────────────
        public async Task<IActionResult> Edit(int id)
        {
            var trainee = await _context.Trainees.FindAsync(id);
            if (trainee == null) return NotFound();

            var vm = new TraineeFormVM
            {
                Id      = trainee.Id,
                Name    = trainee.Name,
                Imag    = trainee.Imag,
                Address = trainee.Address,
                Grade   = trainee.Grade,
                DeptId  = trainee.DeptId,
                AvailableDepartments = new SelectList(
                    await _context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", trainee.DeptId)
            };

            return View(vm);
        }

        // ── POST: /Trainee/Edit/5 ────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TraineeFormVM vm)
        {
            if (id != vm.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                vm.AvailableDepartments = new SelectList(
                    await _context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", vm.DeptId);
                return View(vm);
            }

            var trainee = await _context.Trainees.FindAsync(id);
            if (trainee == null) return NotFound();

            trainee.Name    = vm.Name.Trim();
            trainee.Imag    = string.IsNullOrWhiteSpace(vm.Imag)    ? null : vm.Imag.Trim();
            trainee.Address = string.IsNullOrWhiteSpace(vm.Address) ? null : vm.Address.Trim();
            trainee.Grade   = string.IsNullOrWhiteSpace(vm.Grade)   ? null : vm.Grade.Trim();
            trainee.DeptId  = vm.DeptId;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Trainee \"{trainee.Name}\" updated successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
