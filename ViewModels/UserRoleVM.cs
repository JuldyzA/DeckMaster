using System.ComponentModel.DataAnnotations;

namespace DeckMaster.ViewModels
{
    public class UserRoleVM
    {
        [Required]
        [Display(Name = "Role Name")]
        public string RoleName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "User Email")]
        public string Email { get; set; }= string.Empty;

    }
}
