using System.ComponentModel.DataAnnotations;

namespace Agriculture.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage ="Username can not be blank!")]
        public string userName { get; set; }

        [Required(ErrorMessage = "Email address can not be blank!")]
        public string mail { get; set; }

        [Required(ErrorMessage = "Password can not be blank!")]
        public string password { get; set; }

        [Required(ErrorMessage = "Confirm your password!")]
        [Compare("password",ErrorMessage ="Passwords do not match, check your password!")]
        public string passwordConfirm { get; set; }
    }
}
