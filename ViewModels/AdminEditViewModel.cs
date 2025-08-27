using System.ComponentModel.DataAnnotations;

namespace Work_Avenue.Models
{
    public class AdminEditViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "First Name must be between {2} and {1} characters.", MinimumLength = 3)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Last Name must be between {2} and {1} characters.", MinimumLength = 3)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        // Password fields are optional for editing
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "Password must be at least {2} characters long.", MinimumLength = 6)]
        public string? Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string? ConfirmPassword { get; set; }

        public DateTime DateRegistered { get; set; }
        public DateTime? DateModified { get; set; }
    }
}
