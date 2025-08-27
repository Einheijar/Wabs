using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Work_Avenue.Models
{
    public class Registration
    {

		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }  // Primary Key
		[Required]
		[StringLength(100, ErrorMessage = "First Name must be between {2} and {1} characters.", MinimumLength = 3)]
		public string FirstName { get; set; }

		[Required]
		[StringLength(100, ErrorMessage = "Last Name must be between {2} and {1} characters.", MinimumLength = 3)]
		public string LastName { get; set; }

		[Required]
		[StringLength(100, ErrorMessage = "Barangay name is required.")]
		public string Barangay { get; set; }

		[Required]
		[StringLength(100, ErrorMessage = "Municipality name is required.")]
		public string Municipality { get; set; }

		[Required]
		[StringLength(100, ErrorMessage = "Province name is required.")]
		public string Province { get; set; }

		[Required]
		[EmailAddress]
		public string Email { get; set; }

		[Required]
		[DataType(DataType.Password)]
		[StringLength(100, ErrorMessage = "Password must be at least {2} characters long.", MinimumLength = 6)]
		public string Password { get; set; }

        [NotMapped] // This ensures the field isn't added to database
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        [Required]
		[Phone]
		public string PhoneNumber { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DateRegistered { get; set; } = DateTime.Now; // Auto-set to current date

        [DataType(DataType.DateTime)]
        public DateTime? DateEdited { get; set; }
    }
}
