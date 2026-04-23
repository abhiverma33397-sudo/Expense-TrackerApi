namespace Expense_TrackerAPI.Model.Dtos.AuthDtos
{
    public class CreateOtpVerifyDto
    {
        public string Email { get; set; }
        public string Otp { get; set; }
    }
}
