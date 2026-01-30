using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ders adı zorunludur")]
        [Display(Name = "Ders Adı")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Navigation property
        public virtual ICollection<ExamResult> ExamResults { get; set; } = new List<ExamResult>();
    }
}
