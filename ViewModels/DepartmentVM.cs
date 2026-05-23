using System.ComponentModel.DataAnnotations;

namespace InstructorApp.ViewModels
{
    // ── Index list row ────────────────────────────────────────────────────────
    public class DepartmentIndexVM
    {
        public int    Id              { get; set; }
        public string Name            { get; set; } = string.Empty;
        public string? Manager        { get; set; }
        public int    InstructorCount { get; set; }
        public int    TraineeCount    { get; set; }
        public int    CourseCount     { get; set; }
    }

    // ── Detail page ──────────────────────────────────────────────────────────
    public class DepartmentDetailVM
    {
        public int    Id              { get; set; }
        public string Name            { get; set; } = string.Empty;
        public string? Manager        { get; set; }
        public List<string> InstructorNames { get; set; } = new();
        public List<string> TraineeNames    { get; set; } = new();
        public List<string> CourseNames     { get; set; } = new();
    }

    // ── Create / Edit form ────────────────────────────────────────────────────
    public class DepartmentFormVM
    {
        public int Id { get; set; }   // 0 = create

        [Required(ErrorMessage = "Department name is required.")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        [Display(Name = "Department Name")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100, ErrorMessage = "Manager name cannot exceed 100 characters.")]
        [Display(Name = "Manager")]
        public string? Manager { get; set; }
    }
}
