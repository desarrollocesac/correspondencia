using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Web.Data.Entities
{
    [Table("TipoDocumentos")]
    public class TipoDocumento
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }
        public bool Estado { get; set; }
    }
}
