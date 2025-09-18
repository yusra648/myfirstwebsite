using System;
using System.ComponentModel.DataAnnotations;

namespace myfirstproject.Models
{
    public class FriendModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string SenderEmail { get; set; }   // jisne request bheji

        [Required]
        public string ReceiverEmail { get; set; } // jisko request gayi

        public string Status { get; set; } = "Pending"; // Pending, Accepted, Rejected

        public DateTime SentAt { get; set; } = DateTime.Now;
    }
}
