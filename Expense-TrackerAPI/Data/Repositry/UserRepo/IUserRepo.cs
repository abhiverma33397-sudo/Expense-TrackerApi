using Expense_TrackerAPI.Model.Domain.Users;
using Expense_TrackerAPI.Model.Dtos.RegisterDtos;
using Microsoft.AspNetCore.Mvc;

namespace Expense_TrackerAPI.Data.Repositry.AuthRegisterRepo
{
    public interface IUserRepo
    {
        public List<User> GetById(int id);
        public User PutById(int id, CreateUpdateUserDto dto);
        public void DeleteById(int id);
        public List<User> GetAll();
        public void Post(CreateUpdateUserDto dto);


    }
}
