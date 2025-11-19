using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Starbucks.Models // <-- THIS IS THE MISSING PIECE
{
    /// <summary>
    /// Represents a message submitted via the Contact Us form.
    /// </summary>
    [Table("tbl_Contact_Messages")]
    public class ContactMessage
    {
        [Key]
        public int MessageID { get; set; }

        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(150)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter a subject.")]
        [StringLength(255)]
        public string Subject { get; set; }

        [Required(ErrorMessage = "The message field cannot be empty.")]
        public string Message { get; set; }

        public DateTime DateSubmitted { get; set; } = DateTime.Now;

        // Optional: For admin to track if the message has been addressed
        public bool IsHandled { get; set; } = false;
    }
}
