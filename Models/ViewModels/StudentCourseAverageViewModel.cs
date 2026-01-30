namespace StudentManagementSystem.Models.ViewModels
{
    public class StudentCourseAverageViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public decimal AverageScore { get; set; }
        public int ExamCount { get; set; }
        public bool IsCompleted { get; set; }
    }
}
