namespace PQRSUsuario.Developer.Repository.Interface
{
    public interface IFuncionarioResponsable
    {
        Task<int> ObtenerId(string funcionario);
    }
}
