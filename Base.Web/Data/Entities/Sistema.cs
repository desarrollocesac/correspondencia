using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Web.Data.Entities
{
    [Table("Sistema")]
    public class Sistema
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }
        [Required]
        [MaxLength(20)]
        public string Siglas { get; set; }
        [Required]
        [MaxLength(100)]
        public string DesarrolladoPor { get; set; }
        [Required]
        [MaxLength(30)]
        public string Telefono { get; set; }
        public DateTime Fecha { get; set; }
    }
}
