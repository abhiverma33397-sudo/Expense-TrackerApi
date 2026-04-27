using Expense_TrackerAPI.Model.Dtos.AuthDtos;
using Expense_TrackerAPI.Model.Dtos.AuthDtos.Auth;

namespace Expense_TrackerAPI.Data.Repositry.AuthRepo
{
    public interface IAuthRepo
    {
        Task < string > PostLogin(CreateLoginDto dto);
        Task<string> PostForgetPassword(string emailId);
        Task<string> PostOtp(CreateOtpVerifyDto dto);

        Task<string> PostChangePassword(int userId, CreateChangePasswordDto dto);
         Task<string> UploadFile(IFormFile file);
    }
}