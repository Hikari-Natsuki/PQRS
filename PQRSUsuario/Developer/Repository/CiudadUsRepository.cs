using Microsoft.EntityFrameworkCore;
using PQRSUsuario.Developer.Data;
using PQRSUsuario.Developer.Model;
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

        // Cualquier ciudad es válida: si no existe en el catálogo, se registra automáticamente.
        public async Task<int> ObtenerId(string nombreCiudad)
            {
                try
                {
                    var normalizado = TextNormalizer.Normalize(nombreCiudad);
                    var ciudades = await _context.CiudadUsDB.ToListAsync();
                    var ciudad = ciudades.FirstOrDefault(c => TextNormalizer.Normalize(c.CiudadNombre) == normalizado);
                    if (ciudad != null)
                    {
                        return ciudad.CiudadId;
                    }

                    var nuevaCiudad = new Ciudad { CiudadNombre = nombreCiudad.Trim() };
                    _context.CiudadUsDB.Add(nuevaCiudad);
                    await _context.SaveChangesAsync();
                    return nuevaCiudad.CiudadId;
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al obtener el ID de la ciudad: {ex.Message}");
                }
        }
    }
}
