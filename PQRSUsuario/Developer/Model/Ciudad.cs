using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PQRSUsuario.Developer.Model
{
    [Table("ciudadpqrs")]
    public class Ciudad
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ciudadid")]
        public int CiudadId { get; set; }

        [Column("nombreciudad")]
        public string CiudadNombre { get; set; } = string.Empty;
    }
}
