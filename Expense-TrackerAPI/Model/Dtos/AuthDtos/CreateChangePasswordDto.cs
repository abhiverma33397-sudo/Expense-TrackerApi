namespace Expense_TrackerAPI.Model.Dtos.AuthDtos
{
    public class CreateChangePasswordDto
    {
        
        public string Email { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }


}

