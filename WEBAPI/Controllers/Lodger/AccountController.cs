using Domain.DTO.Lodger;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BLL.Lodger.Interfaces;
using Domain.Enitites;
using AutoMapper;

namespace Hotel.Controllers.Lodger
{
    
    [ApiController]
    [Route("api/lodger")]
    public class AccountController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public AccountController(IUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

        [HttpPost("create-account")]
        public IActionResult CreateAccount(CreateAccountDto dto)
        {
            var user = _mapper.Map<User>(dto);
            var result = _userService.CreateAccount(user);

            if (!result.Success)
                return BadRequest(result.ErrorMessage);

            return Ok("Account created");
        }
    }
}
