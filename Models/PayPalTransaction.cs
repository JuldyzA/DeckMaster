using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
namespace DeckMaster.Models
{
    [Index(nameof(PayPalCaptureId), IsUnique = true)]
    [Index(nameof(PayPalOrderId))]
    [Index(nameof(PaidAtUtc))]
    public class PayPalTransaction
    {
        [Key]
        public int Id { get; set; }

        // PayPal order id 
        [Required]
        [StringLength(64)]
        public string PayPalOrderId { get; set; } = string.Empty;

        // PayPal capture id 
        [Required]
        [StringLength(64)]
        public string PayPalCaptureId { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
       
        public decimal Amount { get; set; }

        [Required]
        [StringLength(3)]
        [RegularExpression("^[A-Z]{3}$", ErrorMessage = "Currency must be 3 uppercase letters (e.g., CAD).")]
        public string Currency { get; set; } = "CAD";


        [EmailAddress]
        [StringLength(254)]
        public string? PayerEmail { get; set; }
        

        [StringLength(120)]
        public string? PayerName { get; set; }


        [Required]
        public DateTime PaidAtUtc { get; set; }


        // "paypal", "card", etc. 
        [Required]
        [StringLength(20)]
        public string MethodOfPayment { get; set; } = "paypal";

       
        [StringLength(30)]
        public string? Status { get; set; }

        
        public string? AppUserId { get; set; }

        [ForeignKey(nameof(AppUserId))]
        public IdentityUser? AppUser { get; set; }
    }
}
