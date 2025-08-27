using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace Work_Avenue.Models
{
    public class Application
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required, EmailAddress]
        public string EmailAddress { get; set; }

        [Required, Phone]
        public string ContactNumber { get; set; }

        [Required, Range(18, 65)]
        public int Age { get; set; }

        [Required]
        public string JobPosition { get; set; }

        [Required]
        public string JobLocation { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime PreferredInterviewDate { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan PreferredInterviewTime { get; set; }

        [MaxLength(200)]
        public string? CoverLetter { get; set; }

        // This field needs to be required in the database
        [Required]
        public string ResumePath { get; set; }

        public string? AdditionalDocumentsPath { get; set; }

        // But the file input in the form should be optional during edits
        [NotMapped]
        public IFormFile? Resume { get; set; }  // Make nullable

        [NotMapped]
        public IFormFile? AdditionalDocuments { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DateRegistered { get; set; } = DateTime.Now;

        [NotMapped]
        public string? CurrentResumeName { get; set; }

        [NotMapped]
        public string? CurrentAdditionalDocumentsName { get; set; }
    }
}