using Core_LoginWebApi.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Core_LoginWebApi.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string GenerateToken(LoginModel loginModel)
        {
            // this is for making data bundle, min 1
            var claims = new[]
            {
                    new Claim("id", loginModel.UserName),
                    new Claim("username", loginModel.UserName),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var creadential = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenConfig = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creadential
                );

            var token = new JwtSecurityTokenHandler().WriteToken(tokenConfig);

            return token;
        }
    }
}


/*
            * 
            *      a   b   c   d   e                   HmacSha256
            * 
            *      m   l   k   r   z
            *      
            *      
            *      
            *      a   b   c   d   e                   HmacSha3400
            *      q   z   m   n   s
            */
