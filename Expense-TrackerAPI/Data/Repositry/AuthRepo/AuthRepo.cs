using Expense_TrackerAPI.Data.Sevices.TokenSevices;
using Expense_TrackerAPI.Model.Dtos.AuthDtos;
using Expense_TrackerAPI.Model.Dtos.AuthDtos.Auth;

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
            var user = _context.Users.FirstOrDefault(u => u.EmailId == dto.EmailId && u.Password == dto.Password);
            if (user != null)
            {
                return _tokenService.GenerateToken(user.Role);
            }
            return null;
        }

        public bool PostForgetPassword(CreateForgetPasswordDto dto)
        {
            return _context.Users.Any(x => x.EmailId == dto.EmailId);
        }

        public bool PostOtp(CreateOtpVerifyDto dto)
        {
            return true;
        }

        public bool PostChangePassword(CreateChangePasswordDto dto)
        {
            var user = _context.Users.FirstOrDefault(x => x.EmailId == dto.Email);
            if (user == null || dto.NewPassword != dto.ConfirmPassword) return false;

            user.Password = dto.NewPassword;
            return _context.SaveChanges() > 0;
        }
    }
}