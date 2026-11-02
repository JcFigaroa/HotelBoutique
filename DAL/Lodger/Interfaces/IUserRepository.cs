using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enitites;

namespace DAL.Lodger.Interfaces
{
    public interface IUserRepository
    {
        void AddUser(User user);
        User GetByEmail(string email);
    }
}
