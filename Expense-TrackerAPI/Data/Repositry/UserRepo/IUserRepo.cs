using Expense_TrackerAPI.Model.Domain.Users;
using Expense_TrackerAPI.Model.Dtos.RegisterDtos;
using Expense_TrackerAPI.Model.Dtos.UserDtos;
using Microsoft.AspNetCore.Mvc;

namespace Expense_TrackerAPI.Data.Repositry.AuthRegisterRepo
{
    public interface IUserRepo
    {
        //Task<List<GetUserDto>> GetUserById(int id);
         Task<User> PutById(int id, CreateUpdateUserDto dto);
        Task DeleteById(int id);
        Task<List<GetUserDto>> GetUsers();
      Task<string> Post(CreateUpdateUserDto dto);


    }
}
