using System.ComponentModel.DataAnnotations;

namespace Core_LoginWebApi.Models
{
    public class LoginModel
    {
        [Key]
        public string UserName {  get; set; }

        public String Password { get; set; }    
    }
}
