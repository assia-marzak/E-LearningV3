using System.ComponentModel.DataAnnotations;

namespace E_LearningV3.Models
{
    public class DataRequestModel
    {
        [Required]
        public string Language { get; set; } = "fr";

        [Required]
        [Display(Name = "Full name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Type")]
        public string RequestType { get; set; } = "export"; // export or delete

        [Display(Name = "Message")]
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}