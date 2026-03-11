using System.ComponentModel.DataAnnotations;

namespace A4_Full_Crud_App.Models
{
    public class CarUser
    {
        public int Id { get; set; }

        [Required]
        public string UserName { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

        public bool IsAdmin { get; set; }
    }
}
