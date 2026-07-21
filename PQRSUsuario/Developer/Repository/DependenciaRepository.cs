using Microsoft.EntityFrameworkCore;
using PQRSUsuario.Developer.Data;
using PQRSUsuario.Developer.Repository.Interface;

namespace PQRSUsuario.Developer.Repository
{
    public class DependenciaRepository: IDependenciaRepository
    {
        private readonly AppDbContext _context;

        public DependenciaRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<int> ObtenerId(string dependencia)
        {
            var dependenciaf = await _context.DependenciaDB
                .FirstOrDefaultAsync(d => 
                d.Nombre.ToLower().Trim() == dependencia.ToLower().Trim());
            if(dependenciaf != null)
            {
                return dependenciaf.DependenciaId; 
            }
            return 0;
        }
    }
}
