using Base.Web.Utilities;
using System;
using System.ComponentModel.DataAnnotations;

namespace Base.Web.Data.Dtos
{
    public class SistemaDto
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = MensajesValidacion.CampoObligatorio)]
        [MaxLength(100, ErrorMessage = MensajesValidacion.CantidadCaracteres)]
        public string Nombre { get; set; }
        [Required(ErrorMessage = MensajesValidacion.CampoObligatorio)]
        [MaxLength(20, ErrorMessage = MensajesValidacion.CantidadCaracteres)]
        public string Siglas { get; set; }
        [Required(ErrorMessage = MensajesValidacion.CampoObligatorio)]
        [MaxLength(100, ErrorMessage = MensajesValidacion.CantidadCaracteres)]
        public string DesarrolladoPor { get; set; }
        [Required(ErrorMessage = MensajesValidacion.CampoObligatorio)]
        [MaxLength(30, ErrorMessage = MensajesValidacion.CantidadCaracteres)]
        public string Telefono { get; set; }
        public DateTime Fecha { get; set; }
    }
}
