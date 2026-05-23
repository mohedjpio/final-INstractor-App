using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace InstructorApp.ViewModels
{
    // ── Index list row ────────────────────────────────────────────────────────
    public class TraineeIndexVM
    {
        public int    Id             { get; set; }
        public string Name           { get; set; } = string.Empty;
        public string? Imag          { get; set; }
        public string? Address       { get; set; }
        public string? Grade         { get; set; }
        public string DepartmentName { get; set; } = "—";
    }

    // ── Detail page ──────────────────────────────────────────────────────────
    public class TraineeDetailVM
    {
        public int    Id             { get; set; }
        public string Name           { get; set; } = string.Empty;
        public string? Imag          { get; set; }
        public string? Address       { get; set; }
        public string? Grade         { get; set; }
        public string DepartmentName { get; set; } = "—";
        public List<(string Course, string Degree)> Results { get; set; } = new();
    }

    // ── Create / Edit form ────────────────────────────────────────────────────
    public class TraineeFormVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(250)]
        [Display(Name = "Photo URL")]
        public string? Imag { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        [MaxLength(10)]
        public string? Grade { get; set; }

        [Required(ErrorMessage = "Please select a department.")]
        [Display(Name = "Department")]
        public int DeptId { get; set; }

        public SelectList? AvailableDepartments { get; set; }
    }
}
