using Core_LoginWebApi.Models;

namespace Core_LoginWebApi.Services
{
    public interface IJwtService
    {
        string GenerateToken(LoginModel loginModel);
    }
}
