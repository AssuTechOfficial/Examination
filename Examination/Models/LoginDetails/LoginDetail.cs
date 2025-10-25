using System.ComponentModel.DataAnnotations;

namespace Examination.Models.LoginDetails
{
    public class LoginDetail
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string UserType { get; set; }
    }
}
