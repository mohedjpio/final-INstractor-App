using System.ComponentModel.DataAnnotations;

namespace InstructorApp.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Manager { get; set; }

        // Navigation
        public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
        public virtual ICollection<Trainee>    Trainees    { get; set; } = new List<Trainee>();
        public virtual ICollection<Course>     Courses     { get; set; } = new List<Course>();
    }
}
