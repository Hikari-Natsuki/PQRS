using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PQRSUsuario.Developer.Model
{
    [Table("pqrs")]
    public class PQRS
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("pqrsid")]
        public int PqrsId { get; set; }

        [Required]
        [Column("solicitanteid")]
        public int SolicitanteId { get; set; }

        [Column("funcionarioresponsable")]
        public int? FuncionarioResponsable { get; set; }

        [Column("dependenciaasignada")]
        public int? DependenciaAsignada { get; set; }

        [Required]
        [Column("tipopqrs")]
        public int TipoPQRS { get; set; }

        [Required]
        [Column("estadoid")]
        public int EstadoId { get; set; }

        [Required]
        [Column("ciudad")]
        public int Ciudad { get; set; }

        [Required]
        [Column("codigoradicado")]
        public string CodigoRadicado { get; set; } = string.Empty;

        [Required]
        [Column("asunto")]
        public string Asunto { get; set; } = string.Empty;

        [Column("descripcion")]
        public string? Descripcion { get; set; }

        [Required]
        [Column("fecharadicacion")]
        public DateTime FechaRadicacion { get; set; }

        [Required]
        [Column("diashabiles")]
        public int DiasHabiles { get; set; } = 15;

        [Column("fechavencimiento")]
        public DateTime? FechaVencimiento { get; set; }

        [Column("fechacierre")]
        public DateTime? FechaCierre { get; set; }

        [Required]
        [Column("nivelinstancia")]
        public int NivelInstancia { get; set; }

        [Column("respuestafinal")]
        public string? RespuestaFinal { get; set; }

        // Constructor con parámetros
        public PQRS(
            int SolicitanteId,
            int? FuncionarioResponsable,
            int? DependenciaAsignada,
            int TipoPQRS,
            int EstadoId,
            int Ciudad,
            string CodigoRadicado,
            string Asunto,
            string? Descripcion,
            DateTime FechaRadicacion,
            int DiasHabiles,
            DateTime? FechaVencimiento,
            DateTime? FechaCierre,
            int NivelInstancia,
            string? RespuestaFinal)
        {
            this.SolicitanteId = SolicitanteId;
            this.FuncionarioResponsable = FuncionarioResponsable;
            this.DependenciaAsignada = DependenciaAsignada;
            this.TipoPQRS = TipoPQRS;
            this.EstadoId = EstadoId;
            this.Ciudad = Ciudad;
            this.CodigoRadicado = CodigoRadicado;
            this.Asunto = Asunto;
            this.Descripcion = Descripcion;
            this.FechaRadicacion = FechaRadicacion;
            this.DiasHabiles = DiasHabiles;
            this.FechaVencimiento = FechaVencimiento;
            this.FechaCierre = FechaCierre;
            this.NivelInstancia = NivelInstancia;
            this.RespuestaFinal = RespuestaFinal;
        }

        // Constructor sin parámetros
        public PQRS()
        {
        }
    }
}
