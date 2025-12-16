using System;
using System.ComponentModel.DataAnnotations;

namespace DeckMaster.Models
{
    public class SavePayPalTransactionDto
    {
        // PayPal order id (data.orderID / details.id)
        [Required]
        [StringLength(64)]
        public string PayPalOrderId { get; set; } = string.Empty;

        // PayPal capture id (captures[0].id)
        [Required]
        [StringLength(64)]
        public string PayPalCaptureId { get; set; } = string.Empty;

        // Money
        [Range(0.01, 9999999999999999.99)]
        public decimal Amount { get; set; }

        // ISO 4217 currency code: CAD, USD, etc.
        [Required]
        [StringLength(3)]
        [RegularExpression("^[A-Z]{3}$", ErrorMessage = "Currency must be 3 uppercase letters (e.g., CAD).")]
        public string Currency { get; set; } = "CAD";

        // Payer info
        [EmailAddress]
        [StringLength(254)]
        public string? PayerEmail { get; set; }

        [StringLength(120)]
        public string? PayerName { get; set; }

        // When payment happened (UTC). If client doesn't send it, server can set it.
        public DateTime? PaidAtUtc { get; set; }

        // "paypal", "card", etc.
        [Required]
        [StringLength(20)]
        public string MethodOfPayment { get; set; } = "paypal";

        // "COMPLETED", etc.
        [StringLength(30)]
        public string? Status { get; set; }
    }
}
