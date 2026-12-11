using System.ComponentModel.DataAnnotations;

namespace PetStoreWeb.Models
{
    public class RegisterViewModel
    {
        [Display(Name = "顯示名稱 / 暱稱")]
        [StringLength(50, ErrorMessage = "{0} 長度不可超過 {1} 個字元。")]
        public string? DisplayName { get; set; }

        [Display(Name = "電子郵件")]
        [EmailAddress(ErrorMessage = "請輸入有效的電子郵件格式。")]
        public string? Email { get; set; }

        [Display(Name = "手機號碼")]
        [Phone(ErrorMessage = "請輸入有效的手機號碼格式。")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "請輸入密碼。")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "{0} 長度至少需 {2} 個字元。")]
        [DataType(DataType.Password)]
        [Display(Name = "密碼")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "請再次輸入密碼。")]
        [DataType(DataType.Password)]
        [Display(Name = "確認密碼")]
        [Compare(nameof(Password), ErrorMessage = "兩次輸入的密碼不一致。")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }

    public class VerifyContactViewModel
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string Channel { get; set; } = "Email"; // "Email" 或 "Phone"

        [Required]
        public string Destination { get; set; } = string.Empty;

        [Required(ErrorMessage = "請輸入 6 位數驗證碼。")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "驗證碼必須為 6 位數字。")]
        [Display(Name = "驗證碼")]
        public string Code { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "請輸入電子郵件或手機號碼。")]
        [Display(Name = "電子郵件或手機號碼")]
        public string Account { get; set; } = string.Empty;

        [Required(ErrorMessage = "請輸入密碼。")]
        [DataType(DataType.Password)]
        [Display(Name = "密碼")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "記住我")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }
}