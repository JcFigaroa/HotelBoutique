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

        public (bool Success, string ErrorMessage) CreateAccount(CreateAccountDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return (false, "Email and password are required.");

            if (_repo.GetByEmail(dto.Email) != null)
                return (false, "Email already exists.");

            var user = new User
            {
                Name = dto.Name,
                Surname = dto.Surname,
                Birthdate = dto.Birthdate,
                Email = dto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password)

                // Verfiy Password (bool isValid = BCrypt.Net.BCrypt.Verify(password, hashedPassword);)
            };

            Console.WriteLine("BCrypt type: " + BCrypt.Net.BCrypt.HashPassword("test"));
            Console.WriteLine("HASHED: " + user.Password);
            Console.WriteLine($"SERVICE Email: '{dto.Email}'");
            Console.WriteLine($"SERVICE Password: '{dto.Password}'");


            _repo.AddUser(user);

            return (true, null);
        }
    }
}
