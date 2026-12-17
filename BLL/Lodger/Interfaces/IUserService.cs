using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.DTO.Lodger;
using Domain.Enitites;

namespace BLL.Lodger.Interfaces
{
    public interface IUserService
    {
        (bool Success, string ErrorMessage) CreateAccount(User user);
        //Task<User> GetUserByEmailAsync(string email);
        //Task<User> GetUserByIdAsync(int id);
        //Task<User> UpdateUserAsync(User user);
        //Task<bool> DeleteUserAsync(int id);
        
    }
}
