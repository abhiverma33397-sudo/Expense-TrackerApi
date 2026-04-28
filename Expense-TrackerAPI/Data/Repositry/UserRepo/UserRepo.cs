using Expense_TrackerAPI.Data.Services.MailServices;
using Expense_TrackerAPI.Data.Sevices.MailServices;
using Expense_TrackerAPI.Model.Domain.Users;
using Expense_TrackerAPI.Model.Dtos.RegisterDtos;
using Expense_TrackerAPI.Model.Dtos.UserDtos;
using Microsoft.EntityFrameworkCore;

namespace Expense_TrackerAPI.Data.Repositry.AuthRegisterRepo
{
    public class UserRepo : IUserRepo
    {
        private readonly DataContext _context;
        private readonly IMailServices _mailService;

        public UserRepo(DataContext context, IMailServices mailService)
        {
            _context = context;
            _mailService = mailService;
        }

      
        public async Task<string> Post(CreateUpdateUserDto dto)
        {
            if (await _context.Users.AnyAsync(x => x.EmailId == dto.EmailId))
                return "Email already exists.";

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                EmailId = dto.EmailId,
                Password = dto.Password,
                Role = dto.Role,
                IsVerified = false
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var otp = new Random().Next(100000, 999999);

            var otpEntity = new OtpVerify
            {
                UserId = user.Id,
                OtpCode = otp,
                CreatedAt = DateTime.UtcNow,
                ExpiryTime = DateTime.UtcNow.AddMinutes(5)
            };

            await _context.OtpVerify.AddAsync(otpEntity);
            await _context.SaveChangesAsync();

            var mailMessage = new MailMessage
            {
                To = user.EmailId,
                Subject = "Email Verification OTP",
                Body = $"Your OTP is <b>{otp}</b>. It will expire in 5 minutes."
            };

            try
            {
                await _mailService.SendEmail(mailMessage);

                return $"Registration successful. OTP has been sent to {user.EmailId}. Please verify your email before logging in.";
            }
            catch (Exception ex)
            {
                return $"User registered, but OTP email could not be sent. Error: {ex.Message}";
            }
        }

        public async Task<User> PutById(int id, CreateUpdateUserDto dto)
        {
            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null)
                return null;

            existingUser.FirstName = dto.FirstName;
            existingUser.LastName = dto.LastName;
            existingUser.EmailId = dto.EmailId;

            await _context.SaveChangesAsync();

            return existingUser;
        }

        public async Task<List<GetUserDto>> GetUsers()
        {
            return await _context.Users
                .Select(u => new GetUserDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    EmailId = u.EmailId,
                    Role = u.Role
                })
                .ToListAsync();
        }

        public async Task DeleteById(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
    }
}