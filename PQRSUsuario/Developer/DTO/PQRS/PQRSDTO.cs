namespace PQRSUsuario.Developer.DTO.PQRS
{
    public class PQRSDTO
    {
        public int PQRSId { get; set; }
        public string SolicitanteNombre { get; set; } = string.Empty;
        public string? FuncionarioResponsable { get; set; }
        public string? DependenciaAsignada { get; set; }
        public string TipoPQRS { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string Ciudad { get; set; } = string.Empty;
        public string CodigoRadicado { get; set; } = string.Empty;  
        public string Asunto { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public DateTime FechaRadicacion { get; set; }
        public int DiasHabiles { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public DateTime? FechaCierre { get; set; }
        public int NivelInstancia { get; set; }
        public string? RespuestaFinal { get; set; }
    }
}
