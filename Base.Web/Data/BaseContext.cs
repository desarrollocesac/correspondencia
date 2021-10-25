using Base.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Base.Web.Data
{
    public class BaseContext : AuditoriaContext
    {
        public BaseContext(DbContextOptions<BaseContext> options)
            :base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //builder.ApplyConfiguration(new SistemaConfiguration());
            //builder.ApplyConfiguration(new RolConfiguration());
        }

        public DbSet<Sistema> SistemaSet { get; set; }
        public DbSet<TipoDocumento> TipoDocumentoSet { get; set; }
        public DbSet<Dependencia> DependenciaSet { get; set; }
        public DbSet<Documento> DocumentoSet { get; set; }
        public DbSet<HistorialDocumento> HistorialDocumentoSet { get; set; }
    }
}
