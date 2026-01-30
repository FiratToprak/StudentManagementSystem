using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur")]
        [Display(Name = "Ad Soyad")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Öğrenci numarası zorunludur")]
        [Display(Name = "Öğrenci Numarası")]
        [StringLength(20)]
        public string Number { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur")]
        [Display(Name = "E-posta")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "GSM numarası zorunludur")]
        [Display(Name = "GSM Numarası")]
        [StringLength(20)]
        public string GsmNumber { get; set; } = string.Empty;

        // Navigation property
        public virtual ICollection<ExamResult> ExamResults { get; set; } = new List<ExamResult>();
    }
}
