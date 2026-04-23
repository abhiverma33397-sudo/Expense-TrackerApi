using Expense_TrackerAPI.Model.Dtos.AuthDtos;
using Expense_TrackerAPI.Model.Dtos.AuthDtos.Auth;

namespace Expense_TrackerAPI.Data.Repositry.AuthRepo
{
    public interface IAuthRepo
    {
        string PostLogin(CreateLoginDto dto);
        bool PostForgetPassword(CreateForgetPasswordDto dto);
        bool PostOtp(CreateOtpVerifyDto dto);
     
        bool PostChangePassword(CreateChangePasswordDto dto);
    }
}