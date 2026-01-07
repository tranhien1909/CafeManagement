using System.ComponentModel.DataAnnotations;

namespace CafeManagement.Models.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Please enter email or username")]
        [Display(Name = "Email or Username")]
        public string UsernameOrEmail { get; set; } = string.Empty;
    }
}

