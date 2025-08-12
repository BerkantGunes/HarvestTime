using System.ComponentModel.DataAnnotations;

namespace Agriculture.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage ="Username can not be blank!")]
        public string Username { get; set; }
        [Required(ErrorMessage ="Password can not be blank!")]
        public string Password { get; set; }
    }
}
