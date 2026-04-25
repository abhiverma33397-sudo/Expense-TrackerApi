namespace Expense_TrackerAPI.Model.Dtos.UserDtos
{
    public class GetUserDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailId { get; set; }
        public string Role { get; set; }
    }
}
