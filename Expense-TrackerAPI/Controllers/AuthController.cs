using Expense_TrackerAPI.Data;
using Expense_TrackerAPI.Data.Repositry.AuthRepo;
using Expense_TrackerAPI.Data.Services.MailServices;
using Expense_TrackerAPI.Data.Sevices.MailServices;
using Expense_TrackerAPI.Model;
using Expense_TrackerAPI.Model.Dtos.AuthDtos;
using Expense_TrackerAPI.Model.Dtos.AuthDtos.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace Expense_TrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepo _authRepo;
        private readonly DataContext _context;
        private readonly IMailServices _mailService;

        public AuthController(IAuthRepo authRepo, DataContext context, IMailServices mailService)
        {
            _authRepo = authRepo;
            _mailService = mailService  ;
            _context = context;
        }

      
        [HttpPost("login")]
        public IActionResult Login(CreateLoginDto dto)
        {
            var result = _authRepo.PostLogin(dto);

            if (result.StartsWith("Invalid") || result.StartsWith("Please"))
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = result
                });
            }

            return Ok(new
            {
                StatusCode = 200,
                Message = "Login successful.",
                Token = result
            });
        }
        [HttpPost("forget-password")]
        public async Task<IActionResult> PostForgetPassword(CreateForgetPasswordDto dto)
        {
            var result = await _authRepo.PostForgetPassword(dto.EmailId);

            if (result == "User not found.")
                return NotFound(new { Message = result });

            return Ok(new
            {
                Message = "OTP sent successfully",
                Data = result
            });
        }
        [HttpPost("otp-verify")]
        public async Task<IActionResult> PostOtp(CreateOtpVerifyDto dto)
        {
            string result = await _authRepo.PostOtp(dto);

            if (result == "User not found.")
                return NotFound(new { Message = result });

            if (result == "Invalid OTP." || result == "OTP has expired.")
                return BadRequest(new { Message = result });

            return Ok(new
            {
                Message = "OTP verified successfully",
                Data = result
            });
        }

        [Authorize]
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> PostChangePassword(CreateChangePasswordDto dto)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(email))
                return Unauthorized();

            var result = await _authRepo.PostChangePassword(email, dto);

            if (result == "User not found." ||
                result == "Old password is incorrect." ||
                result == "New password and confirm password do not match.")
            {
                return BadRequest(new { Message = result });
            }

            return Ok(new { Message = "Password changed successfully" });
        }
        [HttpPost("upload-file")]
        public async Task<IActionResult> UploadFile([FromForm] FileUploadModel model)
        {
            if (model == null || model.File == null || model.File.Length == 0)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = "No file uploaded."
                });
            }

            var fileName = await _authRepo.UploadFile(model);

            var fileUrl = $"{Request.Scheme}://{Request.Host}/Doc/{fileName}";

            return Ok(new
            {
                StatusCode = 200,
                Message = "File uploaded successfully.",
                FileUrl = fileUrl,
                Description = model.Description,
                UserId = model.UserId
            });
        }
    }
    
    }

