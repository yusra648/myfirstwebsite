using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace myfirstproject.Models
{
    public class ServiceModel
    {
        [Key]
        public int Id { get; set; }

        // Services
        public bool Jokes { get; set; }
        public bool CurrentAffairs { get; set; }
        public bool SportsNews { get; set; }
        public bool NewsAlerts { get; set; }

        // Payment
        [Required]
        public string CardholderName { get; set; }

        [Required]
        [StringLength(16, MinimumLength = 16)]
        public string CardNumber { get; set; }

        [Required]
        public string ExpiryDate { get; set; }

        [Required]
        [StringLength(3, MinimumLength = 3)]
        public string CVV { get; set; }

        public DateTime SubscribedAt { get; set; } = DateTime.Now;
    }
}