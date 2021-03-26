using System.Collections.Generic;

namespace Base.Web.Data.Dtos
{
    public class ManagerUsuarioRolesDto
    {
        public string UsuarioId { get; set; }
        public IList<UsuarioRolesDto> UsuarioRoles { get; set; }
    }
}
