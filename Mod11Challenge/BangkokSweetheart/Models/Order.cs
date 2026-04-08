using System.ComponentModel.DataAnnotations;

namespace BangkokSweetheart.Models
{
    /// <summary>
    /// Represents a customer pre-order placed at the Bangkok Sweetheart pop-up.
    /// Contains contact information and a collection of OrderItems (the sweets they want).
    /// </summary>
    public class Order
    {
        // Primary key
        public int Id { get; set; }

        /// <summary>
        /// Customer's full name for order pickup.
        /// </summary>
        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        [Display(Name = "Your Name")]
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// Customer's email for order confirmation and pop-up notifications.
        /// </summary>
        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Optional phone number for order pickup coordination.
        /// </summary>
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [Display(Name = "Phone Number (Optional)")]
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Any special requests or dietary notes from the customer.
        /// </summary>
        [StringLength(300, ErrorMessage = "Notes cannot exceed 300 characters.")]
        [Display(Name = "Special Notes (Optional)")]
        public string? Notes { get; set; }

        /// <summary>
        /// When the order was placed. Auto-set on creation.
        /// </summary>
        [Display(Name = "Order Date")]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Current status of the order.
        /// </summary>
        [Display(Name = "Status")]
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        /// <summary>
        /// Optional foreign key linking this order to the pop-up event for pickup.
        /// Null if no event was scheduled when the order was placed.
        /// </summary>
        [Display(Name = "Pickup Event")]
        public int? EventId { get; set; }

        /// <summary>
        /// Navigation property to the associated Event.
        /// </summary>
        public Event? Event { get; set; }

        /// <summary>
        /// Whether payment has been confirmed by admin (via Venmo).
        /// </summary>
        [Display(Name = "Payment Confirmed")]
        public bool PaymentConfirmed { get; set; } = false;

        /// <summary>
        /// The line items in this order — one per sweet selected.
        /// </summary>
        public List<OrderItem> Items { get; set; } = new();
    }

    /// <summary>
    /// Tracks the lifecycle of an order from submission to completion.
    /// </summary>
    public enum OrderStatus
    {
        [Display(Name = "Pending")]
        Pending,

        [Display(Name = "Confirmed")]
        Confirmed,

        [Display(Name = "Ready for Pickup")]
        Ready,

        [Display(Name = "Completed")]
        Completed,

        [Display(Name = "Cancelled")]
        Cancelled
    }
}
