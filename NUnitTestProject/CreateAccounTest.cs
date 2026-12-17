using BLL.Lodger.Services;
using Domain.DTO.Lodger;
using Domain.Enitites;
using Moq;
using NUnit.Framework;

namespace NUnitTestProject
{
    public class CreateAccounTest
    {

        private Mock<DAL.Lodger.Interfaces.IUserRepository> _userRepositoryMock;
        private UserService _userService;

        [SetUp]
        public void Setup()
        {
            _userRepositoryMock = new Mock<DAL.Lodger.Interfaces.IUserRepository>();
            _userService = new UserService(_userRepositoryMock.Object);
        }

        [Test]
        public void CreateAccount_ShouldFail_WhenEmailIsEmpty()
        {
            var user = new User
            {
                Name = "John",
                Surname = "Doe",
                Birthdate = new DateOnly(1990, 1, 1),
                Email = "not empty",
                Password = "123"
            };

            var result = _userService.CreateAccount(user);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Email and password are required.", result.ErrorMessage);
        }

        [Test]
        public void CreateAccount_ShouldFail_WhenPasswordIsEmpty()
        {
            var user = new Domain.Enitites.User
            {
                Name = "John",
                Surname = "Doe",
                Birthdate = new DateOnly(1990, 1, 1),
                Email = "test@example.com",
                Password = ""
            };


            var result = _userService.CreateAccount(user);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Email and password are required.", result.ErrorMessage);
        }

    }
}