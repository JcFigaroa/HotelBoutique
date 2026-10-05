using BLL.Lodger.Services;
using Domain.DTO.Lodger;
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
            var dto = new Domain.DTO.Lodger.CreateAccountDto
            {
                Name = "John",
                Surname = "Doe",
                Birthdate = new DateOnly(1990, 1, 1),
                Email = "",
                Password = "123"
            };

            var result = _userService.CreateAccount(dto);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Email and password are required.", result.ErrorMessage);
        }

        [Test]
        public void CreateAccount_ShouldFail_WhenPasswordIsEmpty()
        {
            var dto = new Domain.DTO.Lodger.CreateAccountDto
            {
                Name = "John",
                Surname = "Doe",
                Birthdate = new DateOnly(1990, 1, 1),
                Email = "test@example.com",
                Password = ""
            };


            var result = _userService.CreateAccount(dto);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Email and password are required.", result.ErrorMessage);
        }

        //[Test]
        //public void CreateAccount_ShouldFail_WhenEmailAlreadyExists()
        //{
        //    var dto = new CreateAccountDto
        //    {
        //        Email = "test@example.com",
        //        Password = "123"
        //    };

        //    _userRepositoryMock.Setup(repo => repo.UserExists(dto.Email)).Returns(true);
        //    var result = _userService.CreateAccount(dto);

        //    Assert.IsFalse(result.Success);
        //    Assert.AreEqual("Email already exists.", result.ErrorMessage);
        //}
    }
}