using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InstructorApp.Models
{
    public class Trainee
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Imag { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        [MaxLength(10)]
        public string? Grade { get; set; }

        [ForeignKey("Department")]
        public int DeptId { get; set; }

        // Navigation
        public virtual Department             Department { get; set; } = null!;
        public virtual ICollection<CrsResult> CrsResults { get; set; } = new List<CrsResult>();
    }
}
