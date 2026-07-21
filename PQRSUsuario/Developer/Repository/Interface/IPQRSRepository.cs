using PQRSUsuario.Developer.DTO.PQRS;
using PQRSUsuario.Developer.Model;

namespace PQRSUsuario.Developer.Repository.Interface
{
    public interface IPQRSRepository
    {
        // Usuario
        Task<PQRS> RegistrarPQRS(PQRS pqrs);
        
        Task<PQRSDTO> ConsultarPQRS(string codigoRadicado);

        Task<List<PQRS>> ObtenerTodosPQRS();

        // Administradores
        Task<List<PQRSDTO>> ObtenerSinAsignar();
        Task<string> AsignarPQRS(int idPQRS, int funcionarioResponsable, int dependenciaAsignada);

        // Empleados
        Task<List<PQRSDTO>> ObtenerPQRSFuncionario(int funcionarioResponsableId, string? estado);

        // Solicitante
        Task<List<PQRSDTO>> ObtenerPQRSSolicitante(int solicitanteId);

        Task<PQRSDTO> ResponderDTO(int PQRSId, PQRSResponderDTO pqrsResponder);
    }
}
