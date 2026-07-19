using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PQRSUsuario.Developer.Model
{
    [Table("tipospqrs")]
    public class TipoPQRS
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("tipopqrsid")]
        public int TipoPQRSId { get; set; }

        [Column("tipo")]
        public string Tipo { get; set; } = string.Empty;

        [Column("diaslimiteresp")]
        public int DiasLimiteResp { get; set; }
    }
}
