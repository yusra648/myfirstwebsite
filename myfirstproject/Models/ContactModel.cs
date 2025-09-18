using System.ComponentModel.DataAnnotations;

namespace myfirstproject.Models
{
    public class ContactModel
    {
        [Key]
        public int ContactId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Mobile number is required")]
        [RegularExpression(@"^(\+?\d{7,15})$", ErrorMessage = "Enter a valid phone number with country code (e.g. +923001234567)")]
        public string MobileNumber { get; set; }

    }
}
