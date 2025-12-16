using System.ComponentModel.DataAnnotations;

namespace DeckMaster.Models
{
    public class Product
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Price { get; set; } = string.Empty;

        [Required]
        public string Currency { get; set; } = string.Empty;

        [Required]
        public string Image { get; set; } = string.Empty;
    }
}

