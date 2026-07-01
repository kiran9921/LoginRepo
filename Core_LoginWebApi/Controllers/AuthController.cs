using Core_LoginWebApi.Models;
using Core_LoginWebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Core_LoginWebApi.Controllers
{

    [ApiController]
    //[Route("api/[Controller]")]                 // localhost:4000/api/Auth
    [Route("api/auth")]                 // localhost:4000/api/Auth
    public class AuthController : Controller
    {
        protected readonly IJwtService _jwtService;
        public AuthController(IJwtService jwtService)
        {
            _jwtService = jwtService;
        }


        [HttpGet("test")]           // localhost:4000/api/Auth/test
        //[HttpGet("/test")]           // localhost:4000/test
        public IActionResult Test()
        {
            return Ok("THis is test api");
        }

        //[HttpPost("/api/Login")]
        [HttpPost("login")]
        public IActionResult Login(LoginModel loginModel)
        {
            if (loginModel.UserName == "Keron" && loginModel.Password == "Pass@123")
            {
                var token =  _jwtService.GenerateToken(loginModel);
                return Ok(token);   // status code 200
            }
            
            return Ok(" Token not generated.");
        }
    }
}
