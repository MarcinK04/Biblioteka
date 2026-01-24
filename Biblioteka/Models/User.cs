using Biblioteka.Enums;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Biblioteka.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50)]
        public string Lastname { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Wrong Email address.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password has to have at least 6 characters.")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Role is required.")]
        public bool IsApproved { get; set; } = false;
        public UserRole Role { get; set; } = UserRole.User;
        public Cart? Cart { get; set; }
    }
}
