namespace Expense_TrackerAPI.Model.Domain.Users
{
    public class OtpVerify
    {
        public int Id { get; set; }
        public string EmailId { get;set; }
        public int Otp { get; set; }
    }
}
