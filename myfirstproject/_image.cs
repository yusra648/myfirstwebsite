
using System.ComponentModel.DataAnnotations;

namespace myfirstproject
{
        public class _image
    {
        [Key]
    public string Id { get; set; }

    [Required]
    public string Name { get; set; }

    public string Gender { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public string MaritalStatus { get; set; }

    public string Address { get; set; }

    public string Email { get; set; }

    public string Hobbies { get; set; }

    public string Likes { get; set; }

    public string Dislikes { get; set; }

    public string FavoriteCuisines { get; set; }

    public string Sports { get; set; }

    [Required]
    public IFormFile Photo { get; set; }

    public string Qualification { get; set; }

    public string School { get; set; }

    public string College { get; set; }

    public string WorkStatus { get; set; }

    public string Organization { get; set; }

    public string Designation { get; set; }
}

    }
