using Domain.DTO.Lodger;
using Domain.Enitites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Lodger.Interfaces;

namespace BLL.Lodger.Services
{
    public class UserService : IUserService
    {
        private readonly DAL.Lodger.Interfaces.IUserRepository _repo;

        public UserService(DAL.Lodger.Interfaces.IUserRepository repo)
        {
            _repo = repo;
        }

        public (bool Success, string ErrorMessage) CreateAccount(CreateAccountDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return (false, "Email and password are required.");

            if (_repo.GetByEmail(dto.Email) != null)
                return (false, "Email already exists.");

            var user = new User
            {
                Email = dto.Email,
                Password = dto.Password // plain text for now
            };

            Console.WriteLine($"SERVICE Email: '{dto.Email}'");
            Console.WriteLine($"SERVICE Password: '{dto.Password}'");


            _repo.AddUser(user);

            return (true, null);
        }
    }
}
