using AutoMapper;
using Base.Web.Data;
using Base.Web.Data.Dtos;
using Base.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Base.Web.Services
{
    public class SistemaService
    {
        private readonly BaseContext _context;
        private readonly IMapper _mapper;

        public SistemaService(BaseContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SistemaDto>> Lista(bool trackChanges)
        {
            IEnumerable<SistemaDto> resultado;

            if (trackChanges)
            {
                var lista = await _context.SistemaSet.AsNoTracking().ToListAsync();
                resultado = _mapper.Map<IEnumerable<SistemaDto>>(lista);
            }
            else
            {
                var lista = await _context.SistemaSet.ToListAsync();
                resultado = _mapper.Map<IEnumerable<SistemaDto>>(lista);
            }

            return resultado.OrderBy(x => x.Nombre).ToList();
        }

        public async Task<IEnumerable<SistemaDto>> ListaCondicion(Expression<Func<Sistema, bool>> expression,
        bool trackChanges)
        {
            IEnumerable<SistemaDto> resultado;

            if (trackChanges)
            {
                var lista = await _context.SistemaSet.Where(expression)
                                .AsNoTracking()
                                .OrderBy(x => x.Nombre)
                                .ToListAsync();
                resultado = _mapper.Map<IEnumerable<SistemaDto>>(lista);
            }
            else
            {
                var lista = await _context.SistemaSet.Where(expression).ToListAsync();
                resultado = _mapper.Map<IEnumerable<SistemaDto>>(lista);
            }

            return resultado;
        }

        public async Task<Sistema> Agregar(Sistema entidad)
        {
            _context.SistemaSet.Add(entidad);
            await _context.SaveChangesAsync("Henry");

            return entidad;
        }

        public async Task<bool> Actualizar(Guid id, string valores)
        {
            if (id == null)
                return false;

            var entidad = await BuscarPorId(id);
            if (entidad == null)
                return false;
            
            JsonConvert.PopulateObject(valores, entidad);

            //_context.Entry(entidad).CurrentValues.SetValues(dto);
            await _context.SaveChangesAsync("Henry");

            return true;
        }

        public async Task<bool> Eliminar(Guid id)
        {
            if (id == null)
                return false;

            var entidad = await BuscarPorId(id);
            if (entidad == null)
                return false;

            _context.SistemaSet.Remove(entidad);
            await _context.SaveChangesAsync("Henry");

            return true;
        }

        public Sistema DeTextoToEntidad(string valores)
        {
            var entidad = new Sistema();
            JsonConvert.PopulateObject(valores, entidad);

            return entidad;
        }

        private async Task<Sistema> BuscarPorId(Guid id)
        {
            return await _context.SistemaSet.FindAsync(id);
        }
    }
}
