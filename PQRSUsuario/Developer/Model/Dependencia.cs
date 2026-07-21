using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PQRSUsuario.Developer.Model
{
    [Table("dependenciaspqrs")]
    public class Dependencia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("dependenciaid")]
        public int DependenciaId { get; set; }

        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("codigointerno")]
        public string? CodigoInterno { get; set; }

        [Column("activo")]
        public bool Activo { get; set; } = true;
    }
}
