using Microsoft.EntityFrameworkCore;
using PQRSUsuario.Developer.Data;
using PQRSUsuario.Developer.Repository.Interface;

namespace PQRSUsuario.Developer.Repository
{
    public class CiudadUsRepository: ICiudadUsRepository
    {
        private readonly AppDbContext _context;

        public CiudadUsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> ObtenerId(string nombreCiudad)
            {
                try
                {
                    var ciudad = await _context.CiudadUsDB.FirstOrDefaultAsync(
                        c => c.CiudadNombre.ToLower().Trim() == nombreCiudad.ToLower().Trim()
                    );
                if (ciudad == null)
                    {
                        throw new Exception($"Ciudad '{nombreCiudad}' no encontrada.");
                    }
                    return ciudad.CiudadId;
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al obtener el ID de la ciudad: {ex.Message}");
                }
        }
    }
}
