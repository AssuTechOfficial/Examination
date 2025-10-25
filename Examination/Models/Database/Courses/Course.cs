using System.ComponentModel.DataAnnotations;

namespace Examination.Models.Database.Courses
{
    public class Course
    {
        public int Id { get; set; }
        [Required]
        public string course { get; set; }
        [Required]
        public string StartDate { get; set; }
        [Required]
        public string EndDate { get; set; }
        [Required]
        public decimal Fee { get; set; }
        [Required]
        public string ExamDate { get; set; }
        
    }
}
