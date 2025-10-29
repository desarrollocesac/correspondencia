using Base.Web.Data.Dtos;
using Base.Web.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Base.Web.Data
{
    public class AuditoriaContext : IdentityDbContext<Usuario>
    {
        public AuditoriaContext(DbContextOptions options)
            :base(options)
        {

        }

        public DbSet<Auditoria> AuditoriaLog { get; set; }

        public virtual async Task<int> SaveChangesAsync(string usuarioId = null)
        {
            //AntesGuardar(usuarioId);
            var resultado = await base.SaveChangesAsync();

            return resultado;
        }

        private void AntesGuardar(string usuarioId)
        {
            ChangeTracker.DetectChanges();
            var entradasAuditadas = new List<AuditoriaDto>();

            foreach (var entrada in ChangeTracker.Entries())
            {
                if (entrada.Entity is Auditoria || entrada.State == EntityState.Detached || entrada.State == EntityState.Unchanged)
                    continue;

                var auditoriaDto = new AuditoriaDto(entrada);
                auditoriaDto.NombreTabla = entrada.Entity.GetType().Name;
                auditoriaDto.UsuarioId = usuarioId;
                entradasAuditadas.Add(auditoriaDto);

                foreach (var propiedad in entrada.Properties)
                {
                    string nombrePropiedad = propiedad.Metadata.Name;
                    if (propiedad.Metadata.IsPrimaryKey())
                    {
                        auditoriaDto.LlaveValor[nombrePropiedad] = propiedad.CurrentValue;
                        continue;
                    }

                    switch (entrada.State)
                    {
                        case EntityState.Deleted:
                            auditoriaDto.TipoAuditoria = Enums.TipoAuditoria.Eliminar;
                            auditoriaDto.ValorAntiguo[nombrePropiedad] = propiedad.OriginalValue;
                            break;
                        case EntityState.Modified:
                            if (propiedad.IsModified)
                            {
                                auditoriaDto.ColumnasAfectadas.Add(nombrePropiedad);
                                auditoriaDto.TipoAuditoria = Enums.TipoAuditoria.Actualizar;
                                auditoriaDto.ValorAntiguo[nombrePropiedad] = propiedad.OriginalValue;
                                auditoriaDto.ValorNuevo[nombrePropiedad] = propiedad.CurrentValue;
                            }
                            break;
                        case EntityState.Added:
                            auditoriaDto.TipoAuditoria = Enums.TipoAuditoria.Agregar;
                            auditoriaDto.ValorNuevo[nombrePropiedad] = propiedad.CurrentValue;
                            break;
                    }
                }

            }

            foreach (var entradaAuditada in entradasAuditadas)
            {
                AuditoriaLog.Add(entradaAuditada.ConvertirAuditoria());
            }
        }
    }
}
