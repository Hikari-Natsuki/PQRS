using Microsoft.EntityFrameworkCore;
using PQRSUsuario.Developer.Data;
using PQRSUsuario.Developer.DTO;
using PQRSUsuario.Developer.DTO.PQRS;
using PQRSUsuario.Developer.Model;
using PQRSUsuario.Developer.Repository.Interface;

namespace PQRSUsuario.Developer.Repository
{
    public class PQRSRepository: IPQRSRepository
    {
        private readonly AppDbContext _context;
        
        public PQRSRepository(AppDbContext context)
        {
            _context = context;
        }
        // Usuario
        public async Task<PQRS> RegistrarPQRS(PQRS pqrs)
        {
            try
            {
                var result = await _context.PQRSdb.AddAsync(pqrs);
                await _context.SaveChangesAsync();
                return result.Entity;
            }
            catch (Exception ex)
            {
                throw new Exception($"Internal server error: {ex.Message}");    
            }
        }

        // Consultar PQRS
        public async Task<PQRSDTO> ConsultarPQRS(string codigoRadicado)
        {
            try
            {
                var result = await (from p in _context.PQRSdb
                                    join sol in _context.FuncionarioResponsableDB on p.SolicitanteId equals sol.UsuarioId
                                    join t in _context.TipoPQRSdb on p.TipoPQRS equals t.TipoPQRSId
                                    join est in _context.EstadoDB on p.EstadoId equals est.EstadoId
                                    join ciu in _context.CiudadUsDB on p.Ciudad equals ciu.CiudadId
                                    join funcOpt in _context.FuncionarioResponsableDB on p.FuncionarioResponsable equals funcOpt.UsuarioId into funcGroup
                                    from func in funcGroup.DefaultIfEmpty()
                                    join depOpt in _context.DependenciaDB on p.DependenciaAsignada equals depOpt.DependenciaId into depGroup
                                    from dep in depGroup.DefaultIfEmpty()
                                    where p.CodigoRadicado == codigoRadicado
                                    select new PQRSDTO
                                    {
                                        PQRSId = p.PqrsId,
                                        SolicitanteNombre = sol.NombreCompleto,
                                        FuncionarioResponsable = func != null ? func.NombreCompleto : "Sin asignar",
                                        DependenciaAsignada = dep != null ? dep.Nombre : "Sin asignar",
                                        TipoPQRS = t.Tipo,
                                        Estado = est.NombreEstado,
                                        Ciudad = ciu.CiudadNombre,
                                        CodigoRadicado = p.CodigoRadicado,
                                        Asunto = p.Asunto,
                                        Descripcion = p.Descripcion,
                                        FechaRadicacion = p.FechaRadicacion,
                                        DiasHabiles = p.DiasHabiles,
                                        FechaVencimiento = p.FechaVencimiento,
                                        FechaCierre = p.FechaCierre,
                                        NivelInstancia = p.NivelInstancia,
                                        RespuestaFinal = p.RespuestaFinal
                                    }).FirstOrDefaultAsync();
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Internal server error: {ex.Message}");
            }
        }
        public async Task<List<PQRS>> ObtenerTodosPQRS()
        {
            try
            {
                return await _context.PQRSdb.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Internal server error: {ex.Message}");
            }
        }

        // Administrador
        public async Task<List<PQRSDTO>> ObtenerSinAsignar()
        {
            try
            {
                var result = from p in _context.PQRSdb
                             join sol in _context.FuncionarioResponsableDB on p.SolicitanteId equals sol.UsuarioId
                             join t in _context.TipoPQRSdb on p.TipoPQRS equals t.TipoPQRSId
                             join est in _context.EstadoDB on p.EstadoId equals est.EstadoId
                             join ciu in _context.CiudadUsDB on p.Ciudad equals ciu.CiudadId
                             where p.EstadoId == 1
                             select new PQRSDTO
                             {
                                 PQRSId = p.PqrsId,
                                 SolicitanteNombre = sol.NombreCompleto,
                                 FuncionarioResponsable = "Sin asignar",
                                 DependenciaAsignada = "Sin asignar",
                                 TipoPQRS = t.Tipo,
                                 Estado = est.NombreEstado,
                                 Ciudad = ciu.CiudadNombre,
                                 CodigoRadicado = p.CodigoRadicado,
                                 Asunto = p.Asunto,
                                 Descripcion = p.Descripcion,
                                 FechaRadicacion = p.FechaRadicacion,
                                 DiasHabiles = p.DiasHabiles,
                                 FechaVencimiento = p.FechaVencimiento,
                                 FechaCierre = p.FechaCierre,
                                 NivelInstancia = p.NivelInstancia,
                                 RespuestaFinal = p.RespuestaFinal
                             };
                return await result.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Internal server error: {ex.Message}");
            }
        }
        public async Task<string> AsignarPQRS(int idPQRS, int funcionarioResponsable, int dependenciaAsignada)
        {
            await _context.PQRSdb
                .Where(p => p.PqrsId == idPQRS)
                .ExecuteUpdateAsync(p => p
                    .SetProperty(pqrs => pqrs.FuncionarioResponsable, funcionarioResponsable)
                    .SetProperty(pqrs => pqrs.DependenciaAsignada, dependenciaAsignada)
                    .SetProperty(pqrs => pqrs.EstadoId, 2)
                );
            return "PQRS asignada correctamente.";
        }
        // Empleado
        public async Task<List<PQRSDTO>> ObtenerPQRSFuncionario(int funcionarioResponsableId, string? estado = null)
        {
            var result = from p in _context.PQRSdb

                        join sol in _context.FuncionarioResponsableDB on p.SolicitanteId equals sol.UsuarioId
                        join t in _context.TipoPQRSdb on p.TipoPQRS equals t.TipoPQRSId
                        join est in _context.EstadoDB on p.EstadoId equals est.EstadoId
                        join ciu in _context.CiudadUsDB on p.Ciudad equals ciu.CiudadId
                        join funcOpt in _context.FuncionarioResponsableDB on p.FuncionarioResponsable equals funcOpt.UsuarioId into funcGroup
                        from func in funcGroup.DefaultIfEmpty()

                        join depOpt in _context.DependenciaDB on p.DependenciaAsignada equals depOpt.DependenciaId into depGroup
                        from dep in depGroup.DefaultIfEmpty()

                        where p.FuncionarioResponsable == funcionarioResponsableId

                        select new PQRSDTO
                        {
                            PQRSId = p.PqrsId,
                            SolicitanteNombre = sol.NombreCompleto,
                            FuncionarioResponsable = func != null ? func.NombreCompleto : "Sin asignar",
                            DependenciaAsignada = dep != null ? dep.Nombre : "Sin asignar",
                            TipoPQRS = t.Tipo,
                            Estado = est.NombreEstado,
                            Ciudad = ciu.CiudadNombre,
                            CodigoRadicado = p.CodigoRadicado,
                            Asunto = p.Asunto,
                            Descripcion = p.Descripcion,
                            FechaRadicacion = p.FechaRadicacion,
                            DiasHabiles = p.DiasHabiles,
                            FechaVencimiento = p.FechaVencimiento,
                            FechaCierre = p.FechaCierre,
                            NivelInstancia = p.NivelInstancia,
                            RespuestaFinal = p.RespuestaFinal
                        };

            if (!string.IsNullOrWhiteSpace(estado))
            {
                result = result.Where(p => p.Estado.ToLower() == estado.ToLower());
            }

            return await result.ToListAsync();
        }

        // Solicitante
        public async Task<List<PQRSDTO>> ObtenerPQRSSolicitante(int solicitanteId)
        {
            var result = from p in _context.PQRSdb

                        join sol in _context.FuncionarioResponsableDB on p.SolicitanteId equals sol.UsuarioId
                        join t in _context.TipoPQRSdb on p.TipoPQRS equals t.TipoPQRSId
                        join est in _context.EstadoDB on p.EstadoId equals est.EstadoId
                        join ciu in _context.CiudadUsDB on p.Ciudad equals ciu.CiudadId
                        join funcOpt in _context.FuncionarioResponsableDB on p.FuncionarioResponsable equals funcOpt.UsuarioId into funcGroup
                        from func in funcGroup.DefaultIfEmpty()

                        join depOpt in _context.DependenciaDB on p.DependenciaAsignada equals depOpt.DependenciaId into depGroup
                        from dep in depGroup.DefaultIfEmpty()

                        where p.SolicitanteId == solicitanteId

                        select new PQRSDTO
                        {
                            PQRSId = p.PqrsId,
                            SolicitanteNombre = sol.NombreCompleto,
                            FuncionarioResponsable = func != null ? func.NombreCompleto : "Sin asignar",
                            DependenciaAsignada = dep != null ? dep.Nombre : "Sin asignar",
                            TipoPQRS = t.Tipo,
                            Estado = est.NombreEstado,
                            Ciudad = ciu.CiudadNombre,
                            CodigoRadicado = p.CodigoRadicado,
                            Asunto = p.Asunto,
                            Descripcion = p.Descripcion,
                            FechaRadicacion = p.FechaRadicacion,
                            DiasHabiles = p.DiasHabiles,
                            FechaVencimiento = p.FechaVencimiento,
                            FechaCierre = p.FechaCierre,
                            NivelInstancia = p.NivelInstancia,
                            RespuestaFinal = p.RespuestaFinal
                        };

            return await result.OrderByDescending(p => p.FechaRadicacion).ToListAsync();
        }

        public async Task<PQRSDTO> ResponderDTO(int PQRSId, PQRSResponderDTO pqrsResponder)
        {
            await _context.PQRSdb
                .Where(p => p.PqrsId == PQRSId)
                .ExecuteUpdateAsync(p => p
                    .SetProperty(pqrs => pqrs.RespuestaFinal, pqrsResponder.Respuesta)
                    .SetProperty(pqrs => pqrs.EstadoId, 3)
                    .SetProperty(pqrs => pqrs.NivelInstancia, 1)
                    .SetProperty(pqrs => pqrs.FechaCierre, DateTime.Now)
                );

            var result = await (from p in _context.PQRSdb
                                join sol in _context.FuncionarioResponsableDB on p.SolicitanteId equals sol.UsuarioId
                                join t in _context.TipoPQRSdb on p.TipoPQRS equals t.TipoPQRSId
                                join est in _context.EstadoDB on p.EstadoId equals est.EstadoId
                                join ciu in _context.CiudadUsDB on p.Ciudad equals ciu.CiudadId
                                join funcOpt in _context.FuncionarioResponsableDB on p.FuncionarioResponsable equals funcOpt.UsuarioId into funcGroup
                                from func in funcGroup.DefaultIfEmpty()
                                join depOpt in _context.DependenciaDB on p.DependenciaAsignada equals depOpt.DependenciaId into depGroup
                                from dep in depGroup.DefaultIfEmpty()
                                where p.PqrsId == PQRSId
                                select new PQRSDTO
                                {
                                    PQRSId = p.PqrsId,
                                    SolicitanteNombre = sol.NombreCompleto,
                                    FuncionarioResponsable = func != null ? func.NombreCompleto : "Sin asignar",
                                    DependenciaAsignada = dep != null ? dep.Nombre : "Sin asignar",
                                    TipoPQRS = t.Tipo,
                                    Estado = est.NombreEstado,
                                    Ciudad = ciu.CiudadNombre,
                                    CodigoRadicado = p.CodigoRadicado,
                                    Asunto = p.Asunto,
                                    Descripcion = p.Descripcion,
                                    FechaRadicacion = p.FechaRadicacion,
                                    DiasHabiles = p.DiasHabiles,
                                    FechaVencimiento = p.FechaVencimiento,
                                    FechaCierre = p.FechaCierre,
                                    NivelInstancia = p.NivelInstancia,
                                    RespuestaFinal = p.RespuestaFinal
                                }).FirstOrDefaultAsync();

            return result;
        }
    }
}
