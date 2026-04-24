namespace Expense_TrackerAPI.Data.Sevices.TokenSevices
{
    public interface ITokenGenerate
    {
        string GenerateToken(int userId, string role);
    }
}
