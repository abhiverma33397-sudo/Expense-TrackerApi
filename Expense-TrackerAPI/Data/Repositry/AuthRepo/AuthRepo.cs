using Expense_TrackerAPI.Data.Sevices.TokenSevices;
using Expense_TrackerAPI.Model.Dtos.AuthDtos;
using Expense_TrackerAPI.Model.Dtos.AuthDtos.Auth;
using Microsoft.EntityFrameworkCore;

namespace Expense_TrackerAPI.Data.Repositry.AuthRepo
{
    public class AuthRepo : IAuthRepo
    {
        private readonly DataContext _context;
        private readonly ITokenGenerate _tokenService;

        public AuthRepo(DataContext context, ITokenGenerate tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

       
        public string PostLogin(CreateLoginDto dto)
        {
            var user = _context.Users
                .FirstOrDefault(x =>
                    x.EmailId == dto.EmailId &&
                    x.Password == dto.Password);

            if (user == null)
                return "Invalid email or password.";

            if (!user.IsVerified)
                return "Please verify your email first using the OTP sent to your registered email address.";

            return _tokenService.GenerateToken(user.Id, user.Role);
        }


        public async Task<string> PostForgetPassword(string emailId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.EmailId == emailId);
            if (user == null)
                return "User not found";

            

            return "OTP sent successfully";
        }

    
        public async Task<string> PostOtp(CreateOtpVerifyDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.EmailId == dto.EmailId);

            if (user == null)
                return "User not found.";

            var otpRecord = await _context.OtpVerify
                .Where(x => x.UserId == user.Id &&
                            x.OtpCode == dto.OtpCode)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            if (otpRecord == null)
                return "Invalid OTP.";

            if (otpRecord.ExpiryTime < DateTime.UtcNow)
                return "OTP has expired.";

            user.IsVerified = true;

            _context.OtpVerify.Remove(otpRecord);
            await _context.SaveChangesAsync();

            return "Email verified successfully. You can now log in.";
        }

        public string PostChangePassword(string email, CreateChangePasswordDto dto)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.EmailId == email);

            if (user == null)
                return "User not found.";

            if (user.Password != dto.OldPassword)
                return "Old password is incorrect.";

            if (dto.NewPassword != dto.ConfirmPassword)
                return "New password and Confirm password do not match.";

            user.Password = dto.NewPassword;

            _context.SaveChanges();

            return "Password changed successfully.";
        }

        public async Task<string> UploadFile(FileUploadModel model)
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Doc");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.File.FileName);
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.File.CopyToAsync(stream);
            }

            return fileName;
        }
    }
}