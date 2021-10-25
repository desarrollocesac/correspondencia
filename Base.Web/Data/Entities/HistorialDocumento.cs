using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Web.Data.Entities
{
    [Table("HistorialDocumento")]
    public class HistorialDocumento
    {
        [Key]
        public Guid Id { get; set; }
        public int Numero { get; set; }
        [MaxLength(350)]
        public string Asunto { get; set; }
        public DateTime? FechaDocumento { get; set; }
        public Guid RemitenteId { get; set; }
        [MaxLength(400)]
        public string Anexo { get; set; }
        public Guid RemitenteAnexoId { get; set; }
        public DateTime? FechaAnexo { get; set; }
        [MaxLength(500)]
        public string Observacion { get; set; }
        [MaxLength(400)]
        public string Notas { get; set; }
        public bool Estado { get; set; }
        public Guid DocumentoId { get; set; }
        public Documento Documento { get; set; }
    }
}
