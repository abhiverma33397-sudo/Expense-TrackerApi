using Expense_TrackerAPI.Data;
using Expense_TrackerAPI.Data.Repositry.AuthRepo;
using Expense_TrackerAPI.Data.Sevices.MailServices;
using Expense_TrackerAPI.Model;
using Expense_TrackerAPI.Model.Dtos.AuthDtos;
using Expense_TrackerAPI.Model.Dtos.AuthDtos.Auth;
using Microsoft.AspNetCore.Authorization;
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
            if (result == null) return BadRequest("Email not found");
            return Ok("OTP sent to your email!");
        }

        [HttpPost("otp-verify")]
        public async Task<IActionResult> PostOtp(CreateOtpVerifyDto dto)
        {
            var result = await _authRepo.PostOtp(dto);
            return Ok(result);
        }


        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> PostChangePassword(CreateChangePasswordDto dto)
        {
            var claimUserId = User.FindFirst("UserId");

            if (claimUserId == null)
                return Unauthorized("Invalid token");

            var userId = Convert.ToInt32(claimUserId.Value);

            var result = await _authRepo.PostChangePassword(userId, dto);

            if (result != "Password changed successfully")
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("upload-file")]
        public async Task<IActionResult> UploadFile(FileUploadModel model)
        {
            if (model == null || model.File == null || model.File.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            var fileName = await _authRepo.UploadFile(model.File);

            var url = $"{Request.Scheme}://{Request.Host}/Doc/{fileName}";

            return Ok(new
            {
                message = "File uploaded successfully",
                fileUrl = url
            });
        }
    }
}