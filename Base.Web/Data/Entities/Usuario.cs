using Microsoft.AspNetCore.Identity;

namespace Base.Web.Data.Entities
{
    public class Usuario : IdentityUser
    {
        public bool Estado { get; set; }
    }
}
