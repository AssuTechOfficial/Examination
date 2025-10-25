using System.ComponentModel.DataAnnotations;

namespace Examination.Models.RegistrationDetails
{
    public class RegistrationDetail
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        [RegularExpression(pattern: "[0-9]{10}")]
        public long Mobile { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
