using AutoMapper;
using Base.Web.Data.Dtos;
using Base.Web.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Base.Web.Services
{
    public class UsuarioService
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly IMapper _mapper;

        public UsuarioService(UserManager<Usuario> userManager, IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Usuario>> ListaUsuario(string idUsuarioActual)
        {
            var lista = await _userManager.Users.Where(a => a.Id != idUsuarioActual)
                .OrderBy(x => x.UserName).ToListAsync();

            return lista;
        }

        public async Task<IdentityResult> AgregarUsuario(UsuarioDto dto)
        {
            var usuario = _mapper.Map<Usuario>(dto);

            return await _userManager.CreateAsync(usuario, dto.Password);
        }

        public async Task<IdentityResult> ActualizarUsuario(string id, string valores)
        {
            var usuario = await UsuarioPorId(id);

            JsonConvert.PopulateObject(valores, usuario);

            return await _userManager.UpdateAsync(usuario);
        }

        public async Task<IdentityResult> EliminarUsuario(string idUsuario)
        {
            var usuario = await UsuarioPorId(idUsuario);

            return await _userManager.DeleteAsync(usuario);
        }

        public async Task<Usuario> UsuarioPorId(string idUsuario)
        {
            return await _userManager.FindByIdAsync(idUsuario);
        }

        public async Task<IdentityResult> AgregarRolUsuario(RolUsuarioDto rolUsuario)
        {
            var usuario = await _userManager.FindByIdAsync(rolUsuario.UsuarioId);

            return await _userManager.AddToRoleAsync(usuario, rolUsuario.NombreRol);
        }

        public async Task<IdentityResult> EliminarRolUsuario(string idUsuario, string nombreRol)
        {
            var usuario = await _userManager.FindByIdAsync(idUsuario);

            return await _userManager.RemoveFromRoleAsync(usuario, nombreRol);
        }

        public UsuarioDto DeTextoToEntidad(string valores)
        {
            var entidad = new UsuarioDto();
            JsonConvert.PopulateObject(valores, entidad);

            return entidad;
        }

        //public async  Task<Usuario> UsuarioAutentificado()
        //{
        //    var usuarioActual = await _userManager.GetUserAsync(HttpContext.User);
        //}
    }
}
