using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PQRSUsuario.Developer.Model
{
    [Table("calendario")]
    public class Calendario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("calendarioid")]
        public int CalendarioId { get; set; }

        [Column("fecha")]
        public DateOnly Fecha { get; set; }

        [Column("festivo")]
        public bool Festivo { get; set; }

    }
}
