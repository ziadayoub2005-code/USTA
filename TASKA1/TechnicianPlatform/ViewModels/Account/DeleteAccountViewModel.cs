using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.Account
{
    // /account/delete: the password (when the account has one) and a confirmation box.
    public class DeleteAccountViewModel
    {
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string? Password { get; set; }

        [Display(Name = "I understand that my account will be closed.")]
        public bool Confirm { get; set; }
    }
}
