using System.ComponentModel.DataAnnotations.Schema;

namespace PQRSUsuario.Developer.DTO.TipoPQRS
{
    public class ResultadoTipoPQRS
    {
        public string Tipo { get; set; } = string.Empty;
        public int DiasLimiteResp { get; set; }
    }
}
