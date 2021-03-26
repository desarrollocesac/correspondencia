using System.ComponentModel.DataAnnotations;

namespace Base.Web.Data.Dtos
{
    public class LoginDto
    {
        [Required]
        public string NombreUsuario { get; set; }
        [Required]
        public string Contrasenia { get; set; }
        public string ReturnUrl { get; set; }
    }
}
