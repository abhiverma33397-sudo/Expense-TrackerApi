using Expense_TrackerAPI.Data;
using Expense_TrackerAPI.Data.Repositry.AuthRepo;
using Expense_TrackerAPI.Data.Sevices.MailServices;
using Expense_TrackerAPI.Model;
using Expense_TrackerAPI.Model.Dtos.AuthDtos;
using Expense_TrackerAPI.Model.Dtos.AuthDtos.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Expense_TrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepo _authRepo;
        private readonly DataContext _context;
        private readonly IMailServices _mailServices;

        public AuthController(IAuthRepo authRepo, DataContext context, IMailServices mailServices)
        {
            _authRepo = authRepo;
            _mailServices = mailServices;
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login(CreateLoginDto dto)
        {
            var token = _authRepo.PostLogin(dto);
            if (token == null) return Unauthorized("Invalid credentials");
            return Ok(new { Token = token });
        }

        [HttpPost("forget-password")]
        public async Task<IActionResult> PostForgetPassword(CreateForgetPasswordDto dto)
        {

           var result = await _authRepo.PostForgetPassword(dto.EmailId);
            if (result==null) return BadRequest("Email not found");
            return Ok("OTP sent to your email!");
        }

        [HttpPost("otp-verify")]
        public IActionResult PostOtp(CreateOtpVerifyDto dto)
        {
            var result = _authRepo.PostOtp(dto);
            if (result==null) return BadRequest("Invalid OTP");
            return Ok("OTP Verification Success!");
        }

        

        //[HttpPost("change-password")]
        //public IActionResult PostChangePassword(CreateChangePasswordDto dto)
        //{
        //    var result = _authRepo.PostChangePassword(dto);
        //    if (!result) return BadRequest("Check your email or passwords do not match");
        //    return Ok("Password Change Success!");
        //}
    }
}