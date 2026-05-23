using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace InstructorApp.ViewModels
{
    // ── Index list row ────────────────────────────────────────────────────────
    public class CourseIndexVM
    {
        public int    Id             { get; set; }
        public string Name           { get; set; } = string.Empty;
        public string? Degree        { get; set; }
        public int?   MinDegree      { get; set; }
        public int?   Hrs            { get; set; }
        public string DepartmentName { get; set; } = "—";
        public int    InstructorCount { get; set; }
    }

    // ── Detail page ──────────────────────────────────────────────────────────
    public class CourseDetailVM
    {
        public int    Id              { get; set; }
        public string Name            { get; set; } = string.Empty;
        public string? Degree         { get; set; }
        public int?   MinDegree       { get; set; }
        public int?   Hrs             { get; set; }
        public string DepartmentName  { get; set; } = "—";
        public List<string> InstructorNames { get; set; } = new();
        public List<(string Trainee, string Degree)> Results { get; set; } = new();
    }

    // ── Create / Edit form ────────────────────────────────────────────────────
    public class CourseFormVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Course name is required.")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(10)]
        [Display(Name = "Degree Grade")]
        public string? Degree { get; set; }

        [Range(0, 100, ErrorMessage = "Min degree must be between 0 and 100.")]
        [Display(Name = "Minimum Degree")]
        public int? MinDegree { get; set; }

        [Range(1, 20, ErrorMessage = "Hours must be between 1 and 20.")]
        [Display(Name = "Credit Hours")]
        public int? Hrs { get; set; }

        [Required(ErrorMessage = "Please select a department.")]
        [Display(Name = "Department")]
        public int DeptId { get; set; }

        // many-to-many instructors
        public List<int> SelectedInstructorIds { get; set; } = new();
        public MultiSelectList? AvailableInstructors { get; set; }
        public SelectList?      AvailableDepartments  { get; set; }
    }
}
