using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Base.Web.Services
{
    public class RolService
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IMapper _mapper;

        public RolService(RoleManager<IdentityRole> roleManager, IMapper mapper)
        {
            _roleManager = roleManager;
            _mapper = mapper;
        }

        public async Task<IEnumerable<IdentityRole>> ListaRoles()
        {
            var lista = await _roleManager.Roles.OrderBy(x => x.Name).ToListAsync();

            return lista;
        }

        public async Task<IdentityRole> RolPorId(string idRol)
        {
            return await _roleManager.FindByIdAsync(idRol);
        }

        public async Task<IdentityResult> AgregarRol(IdentityRole role)
        {
            return await _roleManager.CreateAsync(role);
        }

        public async Task<IdentityResult> EliminarRol(string idRol)
        {
            var rol = await _roleManager.FindByIdAsync(idRol);

            return await _roleManager.DeleteAsync(rol);
        }

        public IdentityRole DeTextoToEntidad(string valores)
        {
            var entidad = new IdentityRole();
            JsonConvert.PopulateObject(valores, entidad);

            return entidad;
        }
    }
}
