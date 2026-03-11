using System.ComponentModel.DataAnnotations;

namespace A4_Full_Crud_App.ViewModels
{
    public class LoginVm
    {
        [Required(ErrorMessage = "Username is required.")]
        public string UserName { get; set; } = "";

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = "";
    }
}
