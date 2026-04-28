using Expense_TrackerAPI.Data.Services.MailServices;
using Expense_TrackerAPI.Data.Sevices.MailServices;
using Expense_TrackerAPI.Model.Domain.Users;
using Expense_TrackerAPI.Model.Dtos.AuthDtos;
using Expense_TrackerAPI.Model.Dtos.AuthDtos.Auth;
using Microsoft.EntityFrameworkCore;

namespace Expense_TrackerAPI.Data.Repositry.AuthRepo
{
    public class AuthRepo : IAuthRepo
    {
        private readonly DataContext _context;
        private readonly ITokenGenerate _tokenService;
        private readonly IMailServices _mailServices;

        public AuthRepo(DataContext context, ITokenGenerate tokenService, IMailServices mailServices)
        {
            _context = context;
            _tokenService = tokenService;
            _mailServices = mailServices;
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
                return "Please verify your email first.";

            return _tokenService.GenerateToken(user.Id, user.Role, user.EmailId);
        }


        public async Task<string> PostOtp(CreateOtpVerifyDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.EmailId == dto.EmailId);

            if (user == null)
                return "User not found.";

            var otpRecord = await _context.OtpVerify
                .Where(x =>
                    x.UserId == user.Id &&
                    x.OtpCode == dto.OtpCode)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            if (otpRecord == null)
                return "Invalid OTP.";

            if (otpRecord.ExpiryTime < DateTime.UtcNow)
                return "OTP has expired.";

            _context.OtpVerify.Remove(otpRecord);

           
            if (!user.IsVerified)
            {
                user.IsVerified = true;
                await _context.SaveChangesAsync();
                return "Email verified successfully.";
            }

            await _context.SaveChangesAsync();

            return _tokenService.GenerateToken(user.Id, user.Role, user.EmailId);
        }
        public async Task<string> PostForgetPassword(string emailId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.EmailId == emailId);

            if (user == null)
                return "User not found.";

            var otp = new Random().Next(100000, 999999);

            var otpRecord = new OtpVerify
            {
                UserId = user.Id,
                OtpCode = otp,
                CreatedAt = DateTime.UtcNow,
                ExpiryTime = DateTime.UtcNow.AddMinutes(5)
            };

            await _context.OtpVerify.AddAsync(otpRecord);
            await _context.SaveChangesAsync();

           
            var mailMessage = new MailMessage
            {
                To = user.EmailId,
                Subject = "Password Reset OTP",
                Body = $"Your OTP is <b>{otp}</b>. It will expire in 5 minutes."
            };

            await _mailServices.SendEmail(mailMessage);

            return $"OTP sent successfully to {emailId}.";
        }


        public async Task<string> PostChangePassword(string email, CreateChangePasswordDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.EmailId == email);

            if (user == null)
                return "User not found.";
                
            if (user.Password != dto.OldPassword)
                return "Old password is incorrect.";

            if (dto.NewPassword != dto.ConfirmPassword)
                return "New password and confirm password do not match.";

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