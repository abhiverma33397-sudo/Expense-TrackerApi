namespace Expense_TrackerAPI.Model.Dtos.RegisterDtos
{
    public class CreateUpdateUserDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailId { get; set; }

        public string Password { get; set; }
        public string Role { get; set; }
    }
}
