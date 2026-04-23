using Expense_TrackerAPI.Model.Domain.Users;
using Expense_TrackerAPI.Model.Dtos.RegisterDtos;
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

        public List<User> GetById(int id)
        {
           return _context.Users.Where(r => r.Id == id).ToList();
        }

        public User PutById(int id, CreateUpdateUserDto dto)
        {
           
            var existingRegister = _context.Users.FirstOrDefault(r => r.Id == id);

            if (existingRegister != null)
            {
                
                existingRegister.FirstName = dto.FirstName;
                existingRegister.LastName = dto.LastName;
                existingRegister.EmailId = dto.EmailId;
                existingRegister.Password = dto.Password;

                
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


        public List<User> GetAll()
        {
            return _context.Users.ToList();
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
