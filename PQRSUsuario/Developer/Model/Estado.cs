using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PQRSUsuario.Developer.Model
{
    [Table("estados")]
    public class Estado
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("estadoid")]
        public int EstadoId { get; set; }

        [Column("estado")]
        public string NombreEstado { get; set; } = string.Empty;
    }
}
