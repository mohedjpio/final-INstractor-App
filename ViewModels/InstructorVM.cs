using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace InstructorApp.ViewModels
{
    // ── Index list row ────────────────────────────────────────────────────────
    public class InstructorIndexVM
    {
        public int     Id              { get; set; }
        public string  Name            { get; set; } = string.Empty;
        public decimal Salary          { get; set; }
        public string? Address         { get; set; }
        public string? Imag            { get; set; }
        public string  DepartmentNames { get; set; } = "—";
        public string  CourseNames     { get; set; } = "—";
    }

    // ── Detail page ──────────────────────────────────────────────────────────
    public class InstructorDetailVM
    {
        public int     Id              { get; set; }
        public string  Name            { get; set; } = string.Empty;
        public decimal Salary          { get; set; }
        public string? Address         { get; set; }
        public string? Imag            { get; set; }
        public List<string> DepartmentNames { get; set; } = new();
        public List<string> CourseNames     { get; set; } = new();
    }

    // ── Create form ───────────────────────────────────────────────────────────
    public class InstructorCreateVM
    {
        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Imag { get; set; }

        [Required(ErrorMessage = "Salary is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "Salary must be a positive number.")]
        public decimal Salary { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Please select at least one department.")]
        public List<int> SelectedDepartmentIds { get; set; } = new();

        public List<int> SelectedCourseIds { get; set; } = new();

        public MultiSelectList? AvailableDepartments { get; set; }
        public MultiSelectList? AvailableCourses     { get; set; }
    }

    // ── Edit form ─────────────────────────────────────────────────────────────
    public class InstructorEditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Imag { get; set; }

        [Required(ErrorMessage = "Salary is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "Salary must be a positive number.")]
        public decimal Salary { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Please select at least one department.")]
        public List<int> SelectedDepartmentIds { get; set; } = new();

        public List<int> SelectedCourseIds { get; set; } = new();

        public MultiSelectList? AvailableDepartments { get; set; }
        public MultiSelectList? AvailableCourses     { get; set; }
    }
}
