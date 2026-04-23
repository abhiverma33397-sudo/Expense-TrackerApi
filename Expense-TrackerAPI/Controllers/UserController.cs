using Expense_TrackerAPI.Data.Repositry.AuthRegisterRepo;
using Expense_TrackerAPI.Model.Dtos.RegisterDtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Expense_TrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
                private readonly IUserRepo _authrepo;

        public UserController(IUserRepo registerRepo)
        {
            _authrepo = registerRepo;
        }

        [HttpPost]
        public IActionResult Post(CreateUpdateUserDto dto)
        {
            _authrepo.Post(dto);
            return Ok("User Register Successful");
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var register = _authrepo.GetById(id);
            return Ok(register);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, CreateUpdateUserDto dto)
        {
            var register = _authrepo.PutById(id, dto);
            if (register == null)
            {
                return NotFound($"User with ID {id} not found.");
            }
            return Ok(register);
        }

        [HttpGet]
        public IActionResult Get()
        {
           var data= _authrepo.GetAll();
            return Ok(data);
        }

        [HttpDelete]
        public IActionResult DeleteById(int Id)

        {
            _authrepo.DeleteById(Id);
            return Ok("User Deleted Successfully ");
        }
    }
}
