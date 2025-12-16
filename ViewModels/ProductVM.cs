using System.ComponentModel.DataAnnotations;

namespace DeckMaster.ViewModels
{
    public class ProductVM
    {
[Required]
        public int ID { get; set; }
        [Required]

        [Display(Name = "Product Name")]
        public string ProductName { get; set; } = string.Empty;

        [Display(Name = "Description")]
        [Required]
        public string Description { get; set; }= string.Empty;

        [Display(Name = "Price")]
        [Required]
        public string? Price { get; set; }

        [Display(Name = "Currency")]
        [Required]
        public string Currency { get; set; }=string.Empty;

        [Display(Name = "Image")]
        public string? Image { get; set; }
    }
}
