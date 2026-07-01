using Microsoft.EntityFrameworkCore;

namespace Core_LoginWebApi.Models
{
    public class LoginDbContext:DbContext
    {

        public LoginDbContext(DbContextOptions<LoginDbContext> options) : base(options)
        {

        }

        public DbSet<LoginModel> TblLogin {  get; set; }
    }
}
