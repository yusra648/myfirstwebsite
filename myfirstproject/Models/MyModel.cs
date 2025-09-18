using System.ComponentModel.DataAnnotations;

namespace myfirstproject.Models
{
    public class MyModel
    {
            [Key]
            public int Id { get; set; }

            [Required]
            public string Name { get; set; }

            [Required]
            public string Country { get; set; }

            [Required]
            public string Message { get; set; }

        public int UserId { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public bool IsApproved { get; set; } = false;

    }

}
