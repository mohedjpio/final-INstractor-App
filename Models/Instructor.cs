using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InstructorApp.Models
{
    public class Instructor
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Imag { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        // Many-to-many navigation properties
        public virtual ICollection<Course>     TaughtCourses { get; set; } = new List<Course>();
        public virtual ICollection<Department> Departments   { get; set; } = new List<Department>();
    }
}
