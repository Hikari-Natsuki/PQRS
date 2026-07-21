using Microsoft.EntityFrameworkCore;
using PQRSUsuario.Developer.Data;
using PQRSUsuario.Developer.Repository.Interface;

namespace PQRSUsuario.Developer.Repository
{
    public class FuncionarioReponsableRepository: IFuncionarioResponsable
    {
        private readonly AppDbContext _context;

        public FuncionarioReponsableRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> ObtenerId(string funcionario)
        {
            var funcionarioResponsable = await _context.FuncionarioResponsableDB
                .FirstOrDefaultAsync(f => 
                f.NombreCompleto.ToLower().Trim() == funcionario.ToLower().Trim());
            if (funcionarioResponsable != null)
            {
                return funcionarioResponsable.UsuarioId;
            }
            return 0; 
        }
    }
}
