using System.Collections.Generic;

namespace Base.Web.Data.Dtos
{
    public class PermisosDto
    {
        public string RolId { get; set; }
        public IList<RolClaimsDto> RolClaims { get; set; }
    }
}
