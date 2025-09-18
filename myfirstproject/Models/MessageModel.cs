using System;
using System.ComponentModel.DataAnnotations;

namespace myfirstproject.Models
{
    public class MessageModel
    {
        [Key]
        public int MessageId { get; set; }

        [Required]
        public string FromEmail { get; set; } // Kisne bheja

        [Required]
        public string ToEmail { get; set; }   // Kisko bheja

        [Required]
        [StringLength(120, ErrorMessage = "Message can't exceed 120 characters")]
        public string Content { get; set; }

        public DateTime SentAt { get; set; } = DateTime.Now;
    }
}
