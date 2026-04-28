

using Expense_TrackerAPI.Model.Dtos.AuthDtos;
using Expense_TrackerAPI.Model.Dtos.AuthDtos.Auth;

namespace Expense_TrackerAPI.Data.Repositry.AuthRepo
{
    public interface IAuthRepo
    {
        string PostLogin(CreateLoginDto dto);

        Task<string> PostForgetPassword(string emailId);

        Task<string> PostOtp(CreateOtpVerifyDto dto);


        Task<string> PostChangePassword(string email, CreateChangePasswordDto dto);

        Task<string> UploadFile(FileUploadModel model);
    }
}