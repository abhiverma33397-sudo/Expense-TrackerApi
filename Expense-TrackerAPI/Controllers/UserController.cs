using Expense_TrackerAPI.Data.Repositry.AuthRegisterRepo;
using Expense_TrackerAPI.Model.Dtos.RegisterDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Expense_TrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepo _userRepo;

        public UserController(IUserRepo userRepo)
        {
            _userRepo = userRepo;
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateUpdateUserDto dto)
        {
            var result = await _userRepo.Post(dto);

            return Ok(new
            {
                StatusCode = 200,
                Message = result
            });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Put(int id, CreateUpdateUserDto dto)
        {
            var user = await _userRepo.PutById(id, dto);

            if (user == null)
            {
                return NotFound(new
                {
                    StatusCode = 404,
                    Message = $"User with ID {id} not found."
                });
            }

            return Ok(new
            {
                StatusCode = 200,
                Message = "User updated successfully.",
                Data = user
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userRepo.GetUsers();

            return Ok(new
            {
                StatusCode = 200,
                Message = "Users fetched successfully.",
                Data = users
            });
        }

        [HttpDelete("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteById(int id)
        {
            await _userRepo.DeleteById(id);

            return Ok(new
            {
                StatusCode = 200,
                Message = "User deleted successfully."
            });
        }
    }
}