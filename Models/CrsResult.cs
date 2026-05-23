using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InstructorApp.Models
{
    public class CrsResult
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(10)]
        public string? Degree { get; set; }

        [ForeignKey("Course")]
        public int CrsId { get; set; }

        [ForeignKey("Trainee")]
        public int TraineeId { get; set; }

        // Navigation
        public virtual Course   Course  { get; set; } = null!;
        public virtual Trainee  Trainee { get; set; } = null!;
    }
}
