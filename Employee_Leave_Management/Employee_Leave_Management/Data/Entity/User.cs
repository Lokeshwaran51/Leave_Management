using System.ComponentModel.DataAnnotations;

namespace Employee_Leave_Management.Data.Entity
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [MaxLength(150)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MaxLength(255)]
        public string PasswordHash { get; set; }

        //[Required(ErrorMessage = "Full name is required")]
        [MaxLength(200)]
        public string FullName { get; set; }

       // [Required(ErrorMessage = "Role is required")]
        [MaxLength(50)]
        public string Role { get; set; }

       // [Required]
        public bool IsActive { get; set; } = true;

       // [Required]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
