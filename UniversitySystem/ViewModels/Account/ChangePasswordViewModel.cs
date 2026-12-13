using System.ComponentModel.DataAnnotations;

namespace UniversitySystem.ViewModels.Account;

public class ChangePasswordViewModel {
    [Required, DataType(DataType.Password)] [Display(Name = "Current password")] public string CurrentPassword { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password)] [Display(Name = "New password")] public string NewPassword { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(NewPassword), ErrorMessage = "The passwords don't match.")] [Display(Name = "Repeat new password")] public string ConfirmPassword { get; set; } = "";
}
