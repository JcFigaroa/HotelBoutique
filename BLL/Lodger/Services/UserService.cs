using Domain.DTO.Lodger;
using Domain.Enitites;
using System;
using BLL.Lodger.Interfaces;
using BCrypt.Net;


namespace BLL.Lodger.Services
{
    public class UserService : IUserService 
    {
        private readonly DAL.Lodger.Interfaces.IUserRepository _repo;

        public UserService(DAL.Lodger.Interfaces.IUserRepository repo)
        {
            _repo = repo;
        }

        public (bool Success, string ErrorMessage) CreateAccount(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Email) || string.IsNullOrWhiteSpace(user.Password))
                return (false, "Email and password are required.");

            if (_repo.GetByEmail(user.Email) != null)
                return (false, "Email already exists.");

            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);


            _repo.AddUser(user);

            return (true, null);
        }
    }
}
