using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Web.Data.Entities
{
    [Table("Dependencias")]
    public class Dependencia
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string Nombre { get; set; }
        public bool Estado { get; set; }
    }
}
