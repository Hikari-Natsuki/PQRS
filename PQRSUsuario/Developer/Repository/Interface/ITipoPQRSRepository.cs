using PQRSUsuario.Developer.DTO.TipoPQRS;

namespace PQRSUsuario.Developer.Repository.Interface
{
    public interface ITipoPQRSRepository
    {
        Task<int> ObtenerId(string tipo);
        Task<List<ResultadoTipoPQRS>> ObtenerTipoPQRS();
    }
}
