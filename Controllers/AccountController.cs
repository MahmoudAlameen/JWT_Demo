using JWT_Demo.DTOs;
using JWT_Demo.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JWT_Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        IUserService UserService;
        public AccountController(IUserService userService) 
        {
            UserService = userService;
        }

        [HttpPost("add-user")]
        public async Task<IActionResult> Register(DTOAddUser model)
        {
            if (ModelState.IsValid)
            {
                var result = await UserService.AddUser(model);
                if (result != null && result.Succeeded)
                {
                    return Ok("created successfully");
                }
                else
                {
                    return StatusCode(500, result.Errors.FirstOrDefault());
                }
            }
            return BadRequest();    
        }

        [Authorize]
        [HttpGet("userDetails/{email}")]
        public async Task<IActionResult> GetUser(string email)
        {
            var result = await UserService.GetUser(email);
            if (result != null)
            {
                return Ok(result);
            }
            else
            {
                return StatusCode(204);
            }
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(DTOLogin loginData)
        {
            if (!ModelState.IsValid) 
            {
                return BadRequest(loginData);
            }
            var result =await  UserService.Login(loginData);  
            if (result != null) 
            {
                return Ok(result);
            }
            return StatusCode(401);
        }
    }
}
