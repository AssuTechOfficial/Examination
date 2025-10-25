using System.ComponentModel.DataAnnotations;

namespace Examination.Models.Database.ExamData
{
    public class ExamDetails
    {
        public int Id { get; set; }
        [Required]
        public string StudentName { get; set; }
        [Required]
        public string RegistrationNumber { get; set; }
        [Required]
        public string RegistrationCourse { get; set; }
        [Required]
        public decimal Fee { get; set; }
        [Required]
        public long Mobile { get; set; }
        [Required]
        public string FillDate { get; set; }
        [Required]
        public string ExamDate { get; set; }
        [Required]
        public string Remark { get; set; }
    }
}
