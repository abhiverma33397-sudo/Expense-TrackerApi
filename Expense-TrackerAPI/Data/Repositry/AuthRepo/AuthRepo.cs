using Expense_TrackerAPI.Data.Sevices.MailServices;
using Expense_TrackerAPI.Data.Sevices.TokenSevices;
using Expense_TrackerAPI.Model;
using Expense_TrackerAPI.Model.Dtos.AuthDtos;
using Expense_TrackerAPI.Model.Dtos.AuthDtos.Auth;

using Microsoft.EntityFrameworkCore;


namespace Expense_TrackerAPI.Data.Repositry.AuthRepo;

public class AuthRepo : IAuthRepo
{
    private readonly DataContext _context;
    private readonly ITokenGenerate _tokenService;
    private readonly IMailServices _mailService;

    public AuthRepo(DataContext context, ITokenGenerate tokenService, IMailServices mailService)
    {
        _context = context;
        _tokenService = tokenService;
        _mailService = mailService;
    }

 

  public  async Task<string> PostLogin(CreateLoginDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.EmailId == dto.EmailId && u.Password == dto.Password);
        if (user != null)
        {
            return _tokenService.GenerateToken(user.Role);
        }
        return null;
    }

    public async Task<string> PostForgetPassword(string emailId)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.EmailId == emailId);
        if (user == null)
        {
            return null     ;
        }

        var message = new MailMessage(user.EmailId)
        {
            Subject = "Password reset",
            Body = "Instructions to reset your password have been sent."
        };

        await _mailService.SendMail(message);
        return "OTP sent to your email!";
    }

    public async Task<string> PostOtp(CreateOtpVerifyDto dto)
    {
        var otp = await _context.OtpVerify.FirstOrDefaultAsync(o => o.OtpCode == dto.OtpCode);
        if(otp == null)
        {             return null;
        }
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == otp.UserId);
         return  _tokenService.GenerateToken(user.Role);
    }

   //public async Task<string> PostChangePassword(CreateChangePasswordDto dto)
   // {
        
   // }
}