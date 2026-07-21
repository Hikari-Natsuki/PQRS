namespace PQRSUsuario.Developer.Repository.Interface
{
    public interface ICiudadUsRepository
    {
        Task<int> ObtenerId(string ciudad);
    }
}
