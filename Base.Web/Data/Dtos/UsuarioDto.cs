using System.ComponentModel.DataAnnotations;

namespace Base.Web.Data.Dtos
{
    public class UsuarioDto
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        public string Password { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool Estado { get; set; }
    }
}
