using Microsoft.AspNetCore.Authorization;

namespace Base.Web.Utilities
{
    internal class RequierePermiso : IAuthorizationRequirement
    {
        public string Permiso { get; private set; }

        public RequierePermiso(string permiso)
        {
            Permiso = permiso;
        }
    }
}
