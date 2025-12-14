using System.ComponentModel.DataAnnotations;

namespace Batch33WebApplicatin.ViewModels
{
    public class VerifyEmailViewModel
    {
        [Required(ErrorMessage ="Email is required.")]
        public string Email { get; set; }
    }
}
