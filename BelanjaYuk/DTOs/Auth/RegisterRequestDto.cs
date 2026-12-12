using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.DTOs.Auth;

public class RegisterRequestDto
{
    [Required(ErrorMessage = "Nama lengkap wajib diisi.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Username wajib diisi.")]
    [MinLength(5)]
    [MaxLength(30)]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nomor HP wajib diisi.")]
    [RegularExpression(@"^(\+62|62|0)[0-9]{9,13}$", ErrorMessage = "Nomor HP tidak valid.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(8, ErrorMessage = "Kata sandi minimal 8 karakter.")]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required]
    public string IdGender { get; set; } = string.Empty;

    public string? Address { get; set; }
}