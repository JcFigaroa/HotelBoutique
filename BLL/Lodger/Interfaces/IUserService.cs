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
    }
}
