using System.ComponentModel.DataAnnotations;

namespace BangkokSweetheart.Models
{
    /// <summary>
    /// Represents a single line item in a customer order.
    /// Each order can contain multiple OrderItems (one per sweet selected).
    /// </summary>
    public class OrderItem
    {
        // Primary key
        public int Id { get; set; }

        /// <summary>
        /// Foreign key linking to the parent Order.
        /// </summary>
        [Required]
        public int OrderId { get; set; }

        /// <summary>
        /// Navigation property to the parent Order.
        /// </summary>
        public Order? Order { get; set; }

        /// <summary>
        /// Foreign key linking to the Sweet being ordered.
        /// </summary>
        [Required(ErrorMessage = "Please select a sweet.")]
        [Display(Name = "Sweet")]
        public int SweetId { get; set; }

        /// <summary>
        /// Navigation property to the associated Sweet.
        /// </summary>
        public Sweet? Sweet { get; set; }

        /// <summary>
        /// How many of this sweet the customer wants.
        /// Limited to 12 per item to keep things fair at the pop-up.
        /// </summary>
        [Required(ErrorMessage = "Please enter a quantity.")]
        [Range(1, 12, ErrorMessage = "You can order between 1 and 12 per item.")]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; } = 1;
    }
}
