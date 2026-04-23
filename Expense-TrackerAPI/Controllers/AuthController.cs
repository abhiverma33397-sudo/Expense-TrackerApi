using Expense_TrackerAPI.Data.Repositry.AuthRepo;
using Expense_TrackerAPI.Data.Sevices.MailServices;
using Expense_TrackerAPI.Model;
using Expense_TrackerAPI.Model.Dtos.AuthDtos;
using Expense_TrackerAPI.Model.Dtos.AuthDtos.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Expense_TrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepo _authRepo;
        private readonly IMailServices _mailServices;

        public AuthController(IAuthRepo authRepo, IMailServices mailServices)
        {
            _authRepo = authRepo;
            _mailServices = mailServices;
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
           
            var exists = _authRepo.PostForgetPassword(dto);
            if (!exists)
            {
                return BadRequest("User not found");
            }

           
            Random res = new Random();
            string autoOtp = res.Next(100000, 999999).ToString();

          
            var mail = new MailMessage
            {
                To = dto.EmailId,
                Subject = "Reset Your Password - Expense Tracker",
                Body = $"Your auto-generated OTP is: {autoOtp}. Please do not share it with anyone."
            };

            try
            {
                await _mailServices.SendMail(mail);
                return Ok(new { message = "OTP sent successfully!", email = dto.EmailId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Mail service error: " + ex.Message);
            }
        }

        [HttpPost("otp-verify")]
        public IActionResult PostOtp(CreateOtpVerifyDto dto)
        {
            var result = _authRepo.PostOtp(dto);
            if (!result) return BadRequest("Invalid OTP");
            return Ok("OTP Verification Success!");
        }

        

        [HttpPost("change-password")]
        public IActionResult PostChangePassword(CreateChangePasswordDto dto)
        {
            var result = _authRepo.PostChangePassword(dto);
            if (!result) return BadRequest("Check your email or passwords do not match");
            return Ok("Password Change Success!");
        }
    }
}