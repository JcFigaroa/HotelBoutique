using Domain.DTO.Lodger;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BLL.Lodger.Interfaces;

namespace Hotel.Controllers.Lodger
{
    
    [ApiController]
    [Route("api/lodger")]
    public class AccountController : ControllerBase
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("create-account")]
        public IActionResult CreateAccount(CreateAccountDto dto)
        {
            var result = _userService.CreateAccount(dto);

            if (!result.Success)
                return BadRequest(result.ErrorMessage);

            return Ok("Account created");
        }
    }
}
