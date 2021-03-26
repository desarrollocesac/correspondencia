using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Base.Web.Utilities
{
    internal class PermisoPolicyProvider : IAuthorizationPolicyProvider
    {
        public DefaultAuthorizationPolicyProvider FallbackPolicyProvieder { get; }

        public PermisoPolicyProvider(IOptions<AuthorizationOptions> options)
        {
            FallbackPolicyProvieder = new DefaultAuthorizationPolicyProvider(options);
        }

        public Task<AuthorizationPolicy> GetDefaultPolicyAsync() => FallbackPolicyProvieder.GetDefaultPolicyAsync();

        public Task<AuthorizationPolicy> GetPolicyAsync(string nombrePolitica)
        {
            if (nombrePolitica.StartsWith("Permiso", StringComparison.OrdinalIgnoreCase))
            {
                var politica = new AuthorizationPolicyBuilder();
                politica.AddRequirements(new RequierePermiso(nombrePolitica));
                return Task.FromResult(politica.Build());
            }

            return FallbackPolicyProvieder.GetPolicyAsync(nombrePolitica);
        }

        public Task<AuthorizationPolicy> GetFallbackPolicyAsync() => FallbackPolicyProvieder.GetDefaultPolicyAsync();
    }
}
