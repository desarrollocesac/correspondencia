using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Web.Data.Entities
{
    [Table("Auditorias")]
    public class Auditoria
    {
        [Key]
        public Guid Id { get; set; }
        [MaxLength(100)]
        public string UsuarioId { get; set; }
        [MaxLength(40)]
        public string Tipo { get; set; }
        [MaxLength(50)]
        public string NombreTabla { get; set; }
        public DateTime Fecha { get; set; }
        public string ValorAntiguo { get; set; }
        public string ValorNuevo { get; set; }
        [MaxLength(200)]
        public string ColumnasAfectadas { get; set; }
        [MaxLength(100)]
        public string LlavePrimaria { get; set; }
    }
}
