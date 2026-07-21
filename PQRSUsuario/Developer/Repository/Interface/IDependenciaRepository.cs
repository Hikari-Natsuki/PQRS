namespace PQRSUsuario.Developer.Repository.Interface
{
    public interface IDependenciaRepository
    {
        Task<int> ObtenerId(string dependencia);
    }
}
