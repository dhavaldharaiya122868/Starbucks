using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Starbucks.Models
{
    /// <summary>
    /// Represents a single product line item within a customer's bill.
    /// </summary>
    [Table("tbl_Order_Items")]
    public class OrderItem
    {
        [Key]
        public int ItemID { get; set; }

        // Foreign Key linking back to the main Bill/Order
        [Required]
        public int BillID { get; set; }

        [Required]
        [StringLength(100)]
        public string ProductName { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int Quantity { get; set; } = 1;

        // Calculated property (Price * Quantity)
        [NotMapped]
        public decimal ItemTotal => Price * Quantity;
    }
}
