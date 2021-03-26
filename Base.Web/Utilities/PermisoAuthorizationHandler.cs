using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Base.Web.Utilities
{
    internal class PermisoAuthorizationHandler : AuthorizationHandler<RequierePermiso>
    {
        public PermisoAuthorizationHandler()
        {

        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, RequierePermiso requirement)
        {
            if (context.User == null)
            {
                return;
            }

            var permisos = context.User.Claims.Where(x => x.Type == "Permiso" &&
                                                          x.Value == requirement.Permiso &&
                                                          x.Issuer == "LOCAL AUTHORITY");

            if (permisos.Any())
            {
                context.Succeed(requirement);
                return;
            }
        }
    }
}
