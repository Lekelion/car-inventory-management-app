using System.ComponentModel.DataAnnotations;

namespace A4_Full_Crud_App.Models
{
    public class CarItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Make is required.")]
        [StringLength(50, ErrorMessage = "Make must be 50 characters or fewer.")]
        public string Make { get; set; } = "";

        [Required(ErrorMessage = "Model is required.")]
        [StringLength(50, ErrorMessage = "Model must be 50 characters or fewer.")]
        public string Model { get; set; } = "";

        [Range(1886, 2025, ErrorMessage = "Year must be between 1886 and 2025.")]
        public int Year { get; set; }

        [StringLength(30, ErrorMessage = "Color must be 30 characters or fewer.")]
        public string Color { get; set; } = "";

        [Range(1000, 1000000, ErrorMessage = "Price must be between $1,000 and $1,000,000.")]
        public decimal Price { get; set; }

        public bool IsElectric { get; set; }

        public CarItem() { }
    }
}
