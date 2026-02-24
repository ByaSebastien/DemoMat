using System.ComponentModel.DataAnnotations;

namespace DemoMat.Models.Forms
{
    public class ProductForm
    {
        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public int Price { get; set; }
    }
}
