using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace myfirstproject.Models
{
    public class ProfileModel {
 [Key]
    public int Id { get; set; }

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
    public string Image { get; set; }

    public string Qualification { get; set; }

    public string School { get; set; }

    public string College { get; set; }

    public string WorkStatus { get; set; }

    public string Organization { get; set; }

    public string Designation { get; set; }
}
}
