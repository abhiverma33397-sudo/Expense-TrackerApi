using Expense_TrackerAPI.Data.Repositry.AuthRegisterRepo;
using Expense_TrackerAPI.Model.Dtos.RegisterDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
       
        public IActionResult Post(CreateUpdateUserDto dto)
        {
            _userRepo.Post(dto);
            return Ok("User Register Successful");
        }

        [HttpGet("{id}")]
        //[Authorize(Roles = "Admin,User")]
        public IActionResult Get(int id)
        {
            var register = _userRepo.GetUserById(id);
            return Ok(register);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Put(int id, CreateUpdateUserDto dto)
        {
            var register = _userRepo.PutById(id, dto);
            if (register == null)
            {
                return NotFound($"User with ID {id} not found.");
            }
            return Ok(register);
        }

        [HttpGet]
        //[Authorize(Roles = "Admin,User")]
        public IActionResult Get()
        {
           var data= _userRepo.GetUsers();
            return Ok(data);
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteById(int Id)

        {
            _userRepo.DeleteById(Id);
            return Ok("User Deleted Successfully ");
        }
    }
}
