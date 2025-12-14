using System.ComponentModel.DataAnnotations;

namespace tp_TODO.ViewModels
{
    public class LoginVm
    {
        [Required(ErrorMessage = "login est obligatoire")]
        public string Login { get; set; }

        [Required(ErrorMessage = "password est obligatoire")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}