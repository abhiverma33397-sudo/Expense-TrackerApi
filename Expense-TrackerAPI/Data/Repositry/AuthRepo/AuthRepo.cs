

   
using Expense_TrackerAPI.Data.Sevices.MailServices;
using Expense_TrackerAPI.Data.Sevices.TokenSevices;
using Expense_TrackerAPI.Model.Domain.Users;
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



    public async Task<string> PostLogin(CreateLoginDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.EmailId == dto.EmailId && u.Password == dto.Password);
        if (user == null)
        return "Invalid credentials";


        return _tokenService.GenerateToken(user.Id, user.Role);
    }

    public async Task<string> PostForgetPassword(string emailId)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.EmailId == emailId);

        if (user == null)
            return "User not found";

        
        var activeOtpCount = await _context.OtpVerify
            .CountAsync(x => x.UserId == user.Id &&
                             x.ExpiryTime >= DateTime.UtcNow);

        if (activeOtpCount >= 5)
            return "OTP limit reached. Please try again later.";

        
        var expiredOtps = _context.OtpVerify
            .Where(x => x.UserId == user.Id &&
                        x.ExpiryTime < DateTime.UtcNow);

        _context.OtpVerify.RemoveRange(expiredOtps);

        Random rnd = new Random();
        int otpCode = rnd.Next(1000, 9999);

        var otpEntry = new OtpVerify
        {
            UserId = user.Id,
            OtpCode = otpCode,
            CreatedAt = DateTime.UtcNow,
            ExpiryTime = DateTime.UtcNow.AddMinutes(5)
        };

        await _context.OtpVerify.AddAsync(otpEntry);
        await _context.SaveChangesAsync();

       
        var message = new MailMessage
        {
            To = user.EmailId,
            Subject = "Password Reset OTP",
            Body = $"Your OTP is: {otpCode}. It is valid for 5 minutes."
        };

        await _mailService.SendMail(message);

        return "OTP sent to your email!";
    }
    public async Task<string> PostOtp(CreateOtpVerifyDto dto)
    {
        var otp = await _context.OtpVerify
            .Where(x => x.OtpCode == dto.OtpCode)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync();

        if (otp == null)
            return "Invalid OTP";

        if (otp.ExpiryTime <= DateTime.UtcNow)
            return "OTP expired";

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == otp.UserId);

        if (user == null)
            return "User not found";

       
        _context.OtpVerify.Remove(otp);
        await _context.SaveChangesAsync();

        return _tokenService.GenerateToken(user.Id, user.Role);
    }
    public async Task<string> PostChangePassword(int userId, CreateChangePasswordDto dto)
    {
        
        if (dto.NewPassword != dto.ConfirmPassword)
            return "New password and confirm password do not match";

        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Id == userId && x.Password == dto.OldPassword);

        if (user == null)
            return "Old password is incorrect";

    
        user.Password = dto.NewPassword;

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        return "Password changed successfully";
    }

    public async Task<string> UploadFile(IFormFile file)
    {
        
        if (file == null || file.Length == 0)
        {
            throw new Exception("File is empty");
        }

       
        var maxSize = 5 * 1024 * 1024; 
        if (file.Length > maxSize)
        {
            throw new Exception("File size exceeds limit (5MB)");
        }

       
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
        var extension = Path.GetExtension(file.FileName).ToLower();

        if (!allowedExtensions.Contains(extension))
        {
            throw new Exception("Invalid file type");
        }

       
        var fileName = Guid.NewGuid().ToString() + extension;

        var rootPath = Directory.GetCurrentDirectory();
        var folderPath = Path.Combine(rootPath, "wwwroot/Doc");

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

       
        var filePath = Path.Combine(folderPath, fileName);

       
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

      
        return fileName;
    }
}
