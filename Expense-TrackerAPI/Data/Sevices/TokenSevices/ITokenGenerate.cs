using Expense_TrackerAPI.Model.Domain.Users;

public interface ITokenGenerate
{
    string GenerateToken(int userId, string role, string email);
}