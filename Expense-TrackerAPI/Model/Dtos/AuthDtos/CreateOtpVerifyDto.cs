using System.ComponentModel.DataAnnotations;

public class CreateOtpVerifyDto
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress]
    public string EmailId { get; set; } 

    [Required(ErrorMessage = "OTP is required")]
    [Range(1000, 9999, ErrorMessage = "OTP must be a 4-digit number")]
    public int OtpCode { get; set; }
}