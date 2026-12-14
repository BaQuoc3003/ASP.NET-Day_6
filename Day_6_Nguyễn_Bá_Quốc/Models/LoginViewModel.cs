using System.ComponentModel.DataAnnotations;

namespace Day_6_Nguyễn_Bá_Quốc.Models
{
    public class LoginViewModel
    {
        [EmailAddress]
        public string? Email { get; set; }
        [DataType(DataType.Password)]
        public string? Password { get; set; }
        [DataType(DataType.Password)]

        [Compare("Password")]
        public string? ConfirmPassword { get; set; }
    }
}
