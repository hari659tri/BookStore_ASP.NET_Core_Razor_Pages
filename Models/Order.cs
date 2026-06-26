using System.ComponentModel.DataAnnotations;

namespace BookStore.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        public decimal TotalAmount { get; set; }

        [Required]
        public string Status { get; set; } = "Pending";

        // Payment Information
        public string PaymentStatus { get; set; } = "Pending";

        public string? PaymentId { get; set; }

        public List<OrderItem> OrderItems { get; set; } = new();
    }
}