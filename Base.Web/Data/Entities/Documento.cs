using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Web.Data.Entities
{
    [Table("Documentos")]
    public class Documento
    {
        [Key]
        public Guid Id { get; set; }
        [MaxLength(50)]
        public string Numero { get; set; }
        public string Asunto { get; set; }
        public DateTime? FechaDocumento { get; set; }
        public DateTime? FechaEntrega { get; set; }
        public Guid RemitenteId { get; set; }
        [MaxLength(400)]
        public string Anexo { get; set; }
        public Guid? RemitenteAnexoId { get; set; }
        public DateTime? FechaAnexo { get; set; }
        [MaxLength(500)]
        public string Observacion { get; set; }
        [MaxLength(400)]
        public string Notas { get; set; }
        public bool Estado { get; set; }
        public Guid? TipoDocumentoId { get; set; }

        //Campos agregados
        [Required]
        [MaxLength(80)]
        public string TipoDocumento { get; set; }
        //Relacionada con Dependencia
        public Guid? EnviadoId { get; set; }
        [MaxLength(50)]
        public string NumeroEnvio { get; set; }
        public DateTime? FechaEnvio { get; set; }
        [MaxLength(120)]
        public string Condicion { get; set; }
        [MaxLength(350)]
        public string AsuntoEnvio { get; set; }
        [MaxLength(250)]
        public string DocumentoEscanedo { get; set; }

        //Para el historial del documento.
        public Guid? DocumentoReferenciaId { get; set; }

        //Para determinar si es de recurso humano
        public bool EsRrHh { get; set; }

        [NotMapped]
        public string NumeroAsunto { get {
                return $"{Numero} - {Asunto}";
            } }
    }
}
