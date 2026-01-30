namespace StudentManagementSystem.Models.ViewModels
{
    public class StudentListViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string GsmNumber { get; set; } = string.Empty;
        public int CompletedCoursesCount { get; set; }
        public decimal OverallAverage { get; set; }
    }
}
