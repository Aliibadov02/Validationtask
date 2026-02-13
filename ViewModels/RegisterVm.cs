using System.ComponentModel.DataAnnotations;

namespace AuthDemoMVC.ViewModels;

public class RegisterVm
{
    [Required(ErrorMessage = "Ad Soyad boş ola bilməz")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "Ad Soyad 3-60 arası olmalıdır")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Email boş ola bilməz")]
    [EmailAddress(ErrorMessage = "Email formatı düzgün deyil")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Şifrə boş ola bilməz")]
    [MinLength(6, ErrorMessage = "Şifrə minimum 6 simvol olmalıdır")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Təkrar şifrə boş ola bilməz")]
    [Compare(nameof(Password), ErrorMessage = "Şifrələr eyni deyil")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";
}
