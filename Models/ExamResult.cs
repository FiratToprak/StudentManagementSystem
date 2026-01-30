using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class ExamResult
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Öğrenci")]
        public int StudentId { get; set; }

        [Required]
        [Display(Name = "Ders")]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Not zorunludur")]
        [Display(Name = "Not")]
        [Range(0, 100, ErrorMessage = "Not 0-100 aralığında olmalıdır")]
        public decimal Score { get; set; }

        [Display(Name = "Sınav Tarihi")]
        [DataType(DataType.Date)]
        public DateTime ExamDate { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual Student Student { get; set; } = null!;
        public virtual Course Course { get; set; } = null!;
    }
}
