using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using PQRSUsuario.Developer.Data;
using PQRSUsuario.Developer.DTO.TipoPQRS;
using PQRSUsuario.Developer.Repository.Interface;

namespace PQRSUsuario.Developer.Repository
{
    public class TipoPQRSRepository: ITipoPQRSRepository
    {
        private readonly AppDbContext _context;

        public TipoPQRSRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> ObtenerId(string tipo)
        {
            var normalizado = TextNormalizer.Normalize(tipo);
            var tipos = await _context.TipoPQRSdb.ToListAsync();
            var tipoPQRS = tipos.FirstOrDefault(t => TextNormalizer.Normalize(t.Tipo) == normalizado);
            if (tipoPQRS == null)
            {
                throw new Exception($"Tipo PQRS '{tipo}' no encontrado.");
            }
            return tipoPQRS.TipoPQRSId;
        }
        public async Task<List<ResultadoTipoPQRS>> ObtenerTipoPQRS()
        {
            var resultado = await _context.TipoPQRSdb
            .Select(t => new ResultadoTipoPQRS
            {
                Tipo = t.Tipo,
                DiasLimiteResp = t.DiasLimiteResp
            })
            .ToListAsync();

            return resultado;
        }
        
    }
}
