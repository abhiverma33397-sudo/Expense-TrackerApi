using Expense_TrackerAPI.Model.Domain.Users;
using Expense_TrackerAPI.Model.Dtos.RegisterDtos;
using Expense_TrackerAPI.Model.Dtos.UserDtos;
using Microsoft.AspNetCore.Mvc;

namespace Expense_TrackerAPI.Data.Repositry.AuthRegisterRepo
{
    public interface IUserRepo
    {
        public List<GetUserDto> GetUserById(int id);
        public User PutById(int id, CreateUpdateUserDto dto);
        public void DeleteById(int id);
        public List<GetUserDto> GetUsers();
        public void Post(CreateUpdateUserDto dto);


    }
}
