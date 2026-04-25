using Expense_TrackerAPI.Model.Domain.Users;
using Expense_TrackerAPI.Model.Dtos.RegisterDtos;
using Expense_TrackerAPI.Model.Dtos.UserDtos;
using Microsoft.AspNetCore.Mvc;

namespace Expense_TrackerAPI.Data.Repositry.AuthRegisterRepo
{
    public class UserRepo: IUserRepo
    {
       private readonly DataContext _context;

        public UserRepo(DataContext context)
        {
            _context = context;
        }

        public List<GetUserDto> GetUsers()
        {
           return _context.Users.Select(u=> new GetUserDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                EmailId = u.EmailId,
                Role = u.Role
            }).ToList();
        }

        public User PutById(int id, CreateUpdateUserDto dto)
        {
           
            var existingRegister = _context.Users.FirstOrDefault(r => r.Id == id);

            if (existingRegister != null)
            {
                
                existingRegister.FirstName = dto.FirstName;
                existingRegister.LastName = dto.LastName;
                existingRegister.EmailId = dto.EmailId;
               

                
                _context.SaveChanges();
            }

            return existingRegister;
        }


        public void Post(CreateUpdateUserDto dto)
        {
            var register = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                EmailId = dto.EmailId,
                Password = dto.Password,
                Role=dto.Role
            };
            _context.Users.Add(register);
            _context.SaveChanges();
        }


        public List<GetUserDto> GetUserById(int id)
        {
            return _context.Users.Select(u => new GetUserDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                EmailId = u.EmailId,
                Role = u.Role
            }).Where(u => u.Id == id).ToList();
        }

       

        public void DeleteById(int id)
        {
            var register = _context.Users.FirstOrDefault(r => r.Id == id);
            if (register != null)
            {
                _context.Users.Remove(register);
                _context.SaveChanges();
            }
        }



    }
}
