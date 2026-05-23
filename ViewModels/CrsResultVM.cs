using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace InstructorApp.ViewModels
{
    // ── Index list row ────────────────────────────────────────────────────────
    public class CrsResultIndexVM
    {
        public int    Id          { get; set; }
        public string? Degree     { get; set; }
        public string CourseName  { get; set; } = "—";
        public string TraineeName { get; set; } = "—";
    }

    // ── Detail page ──────────────────────────────────────────────────────────
    public class CrsResultDetailVM
    {
        public int    Id          { get; set; }
        public string? Degree     { get; set; }
        public string CourseName  { get; set; } = "—";
        public string TraineeName { get; set; } = "—";
        public string? TraineeGrade { get; set; }
        public string? DepartmentName { get; set; }
    }

    // ── Create / Edit form ────────────────────────────────────────────────────
    public class CrsResultFormVM
    {
        public int Id { get; set; }

        [MaxLength(10)]
        [Display(Name = "Degree / Grade")]
        public string? Degree { get; set; }

        [Required(ErrorMessage = "Please select a course.")]
        [Display(Name = "Course")]
        public int CrsId { get; set; }

        [Required(ErrorMessage = "Please select a trainee.")]
        [Display(Name = "Trainee")]
        public int TraineeId { get; set; }

        public SelectList? AvailableCourses  { get; set; }
        public SelectList? AvailableTrainees { get; set; }
    }
}
