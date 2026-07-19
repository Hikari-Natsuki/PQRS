using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PQRSUsuario.Developer.DTO.PQRS
{
    public class PQRSRegistroDTO
    {
        public int SolicitanteId { get; set; }
        public string TipoPQRS { get; set; } = string.Empty;
        public string Ciudad { get; set; } = string.Empty;
        public string Asunto { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public DateTime FechaRadicacion { get; set; }
        public DateTime? FechaVencimiento { get; set; }
    }
}
