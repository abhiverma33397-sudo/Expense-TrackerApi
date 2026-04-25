namespace Expense_TrackerAPI.Data.Sevices.FileServices
{
    public interface IFileService
    {
        Task<string> UploadFileAsync(IFormFile file);
    }
}
