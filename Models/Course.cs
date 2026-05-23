using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InstructorApp.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(10)]
        public string? Degree { get; set; }

        public int? MinDegree { get; set; }

        public int? Hrs { get; set; }

        [ForeignKey("Department")]
        public int DeptId { get; set; }

        // Navigation
        public virtual Department                Department  { get; set; } = null!;
        public virtual ICollection<Instructor>   Instructors { get; set; } = new List<Instructor>();
        public virtual ICollection<CrsResult>    CrsResults  { get; set; } = new List<CrsResult>();
    }
}
