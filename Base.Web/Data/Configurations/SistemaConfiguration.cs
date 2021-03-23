using Base.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace Base.Web.Data.Configurations
{
    public class SistemaConfiguration : IEntityTypeConfiguration<Sistema>
    {
        public void Configure(EntityTypeBuilder<Sistema> builder)
        {
            builder.HasData(
                new Sistema
                {
                    Id = new Guid("c9d4c053-49b6-410c-bc78-2d54a9991870"),
                    Nombre = "Proyeto de Inicio Rapido",
                    Siglas = "PrIRa",
                    DesarrolladoPor = "Henry Pimentel",
                    Telefono = "809 - 802 - 0606",
                    Fecha = DateTime.Today
                });
        }
    }
}
