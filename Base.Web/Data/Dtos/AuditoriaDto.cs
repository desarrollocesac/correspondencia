using Base.Web.Data.Entities;
using Base.Web.Data.Enums;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Base.Web.Data.Dtos
{
    public class AuditoriaDto
    {
        public AuditoriaDto(EntityEntry entry)
        {
            Entry = entry;
        }

        public EntityEntry Entry { get; }
        public string UsuarioId { get; set; }
        public string NombreTabla { get; set; }
        public Dictionary<string, object> LlaveValor { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> ValorAntiguo { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> ValorNuevo { get; } = new Dictionary<string, object>();
        public TipoAuditoria TipoAuditoria { get; set; }
        public List<string> ColumnasAfectadas { get; } = new List<string>();

        public Auditoria ConvertirAuditoria()
        {
            var auditoria = new Auditoria();
            auditoria.UsuarioId = UsuarioId;
            auditoria.Tipo = TipoAuditoria.ToString();
            auditoria.NombreTabla = NombreTabla;
            auditoria.Fecha = DateTime.Now;
            auditoria.LlavePrimaria = JsonConvert.SerializeObject(LlaveValor);
            auditoria.ValorAntiguo = ValorAntiguo.Count == 0 ? null : JsonConvert.SerializeObject(ValorAntiguo);
            auditoria.ValorNuevo = ValorNuevo.Count == 0 ? null : JsonConvert.SerializeObject(ValorNuevo);
            auditoria.ColumnasAfectadas = ColumnasAfectadas.Count == 0 ? null : JsonConvert.SerializeObject(ColumnasAfectadas);

            return auditoria;
        }
    }
}
