using PQRSUsuario.Developer.DTO.PQRS;
using PQRSUsuario.Developer.Model;
using PQRSUsuario.Developer.Repository.Interface;

namespace PQRSUsuario.Developer.Service
{
    public class PQRSService
    {
        private readonly IPQRSRepository _pqrsRepository;
        private readonly ITipoPQRSRepository _tipoPQRSRepository;
        private readonly ICiudadUsRepository _ciudadUsRepository;
        private readonly IFuncionarioResponsable _FuncionarioRepository;
        private readonly IDependenciaRepository _dependenciaRepository;

        public PQRSService(
            IPQRSRepository pqrsRepository,
            ITipoPQRSRepository tipoPQRSRepository,
            ICiudadUsRepository ciudadUsRepository,
            IFuncionarioResponsable funcionarioResponsable,
            IDependenciaRepository dependenciaRepository)
        {
            _pqrsRepository = pqrsRepository;
            _tipoPQRSRepository = tipoPQRSRepository;
            _ciudadUsRepository = ciudadUsRepository;
            _FuncionarioRepository = funcionarioResponsable;
            _dependenciaRepository = dependenciaRepository;
        }

        // USUARIO
        public async Task<PQRS> RegistrarPQRS(PQRSRegistroDTO pqrsRegistro)
        {

            // Evitar datos nulos o vacíos
            if (pqrsRegistro.SolicitanteId == 0)
            {
                throw new ArgumentNullException("El id del solicitante es nulo");
            }
            if (string.IsNullOrEmpty(pqrsRegistro.TipoPQRS))
            {
                throw new ArgumentNullException("Selecciona el tipo de PQRS");
            }
            if (string.IsNullOrEmpty(pqrsRegistro.Ciudad))
            {
                throw new ArgumentNullException("Debes de ingresar la ciudad");
            }
            if (string.IsNullOrEmpty(pqrsRegistro.Asunto))
            {
                throw new ArgumentNullException("Debes de ingresar el asunto");
            }
            // Obtener el id del tipo de PQRS y ciudad
            int tipoPQRSId = await _tipoPQRSRepository.ObtenerId(pqrsRegistro.TipoPQRS);
            int ciudadUsId = await _ciudadUsRepository.ObtenerId(pqrsRegistro.Ciudad);

            // Generar código de radicado
            string codigoRadicado = await GenerarCodigo();

            // Traer los dias festivos
            List<DateTime> festivos = await _pqrsRepository.ObtenerFestivos();

            // Calcular la fecha de vencimiento
            DateTime fechaVencimiento = CalcularFechaVencimiento(DateTime.UtcNow, 15, festivos);


            // Crear nueva instancia del PQRS
            PQRS pqrs = new PQRS(
                pqrsRegistro.SolicitanteId,
                null, // FuncionarioResponsable,
                null, // DependenciaAsignada,
                tipoPQRSId,
                1, // EstadoId,
                ciudadUsId,
                codigoRadicado,
                pqrsRegistro.Asunto,
                pqrsRegistro.Descripcion,
                DateTime.UtcNow, // FechaRadicacion,
                15, // DiasHabiles,
                fechaVencimiento, // FechaVencimiento,
                null, // FechaCierre,
                0, // NivelInstancia,
                null
            );

            Console.WriteLine("ID DEL USUARIO INGRESADO: " + pqrsRegistro.SolicitanteId);
            Console.WriteLine("ID DEL ID REGISTRADO: " + pqrs.SolicitanteId);
            Console.WriteLine("---------------------------------------------------------");
            try
            {
                var resultado = await _pqrsRepository.RegistrarPQRS(pqrs);
                return resultado;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar el PQRS: " + ex.Message);
            }
        }

        // Consultar PQRS
        public async Task<PQRSDTO> ConsultarPQRS(string codigoRadicado)
        {
            // Validar datos de entrada
            if (string.IsNullOrEmpty(codigoRadicado))
            {
                throw new ArgumentNullException("El código de radicado es inválido");
            }
            try
            {
                var resultado = await _pqrsRepository.ConsultarPQRS(codigoRadicado);
                return resultado;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar el PQRS: " + ex.Message);
            }
        }
        public async Task<string> GenerarCodigo()
        {
            string cadenaCodigo = "1144";
            string fechaActual = DateTime.Now.ToString("yy");

            // Obtener la lista de PQRS
            List<PQRS> listaPQRS = await _pqrsRepository.ObtenerTodosPQRS();

            // CONTROL DE LISTA VACÍA: Si no hay elementos, el ID máximo por defecto es 0
            int idMaximo = 0;
            if (listaPQRS != null && listaPQRS.Any())
            {
                idMaximo = listaPQRS.Max(p => p.PqrsId);
            }

            int nuevoId = idMaximo + 1;

            cadenaCodigo += "-" + fechaActual + "-" + nuevoId.ToString();

            return cadenaCodigo;
        }

        // ADMINISTRADOR
        public async Task<List<PQRSDTO>> ObtenerSinAsignar()
        {
            try
            {
                var resultado = await _pqrsRepository.ObtenerSinAsignar();
                return resultado;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los PQRS sin asignar: " + ex.Message);
            }
        }

        public async Task<string> AsignarPQRS(int pqrsId, PQRSAsignarDTO pqrsAsig)
        {
            // Validar datos de entrada
            if (pqrsId <= 0)
            {
                throw new ArgumentNullException("El ID del PQRS es inválido");
            }
            if (string.IsNullOrEmpty(pqrsAsig.FuncionarioResponsable))
            {
                throw new ArgumentNullException("El funcionario responsable es inválido");
            }
            if (string.IsNullOrEmpty(pqrsAsig.DependenciaAsignada))
            {
                throw new ArgumentNullException("La dependencia asignada es inválida");
            }

            try
            {
                // Obtener el id del funcionario y dependencia
                int funcionarioId = await _FuncionarioRepository.ObtenerId(pqrsAsig.FuncionarioResponsable);
                int dependenciaId = await _dependenciaRepository.ObtenerId(pqrsAsig.DependenciaAsignada);

                // Asignar el PQRS
                var resultado = await _pqrsRepository.AsignarPQRS(pqrsId, funcionarioId, dependenciaId);
                return resultado;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al asignar el PQRS: " + ex.Message);
            }
        }

        // Empleado
        public async Task<List<PQRSDTO>> ObtenerPQRSFuncionario(int funcionarioResponsableId, string estado)
        {
            // Validar datos de entrada
            if (funcionarioResponsableId <= 0)
            {
                throw new ArgumentNullException("El ID del funcionario responsable es inválido");
            }
            try
            {
                var resultado = await _pqrsRepository.ObtenerPQRSFuncionario(funcionarioResponsableId, estado);
                return resultado;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los PQRS del funcionario: " + ex.Message);
            }
        }

        public async Task<PQRSDTO> Responder(int PQRSId, PQRSResponderDTO pqrsResponder)
        {
            // Validar datos de entrada
            if (PQRSId <= 0)
            {
                throw new ArgumentNullException("El ID del PQRS es inválido");
            }
            if (string.IsNullOrEmpty(pqrsResponder.Respuesta))
            {
                throw new ArgumentNullException("La respuesta es inválida");
            }
            try
            {                                                                                                                                                                           
                var resultado = await _pqrsRepository.Responder(PQRSId, pqrsResponder);
                return resultado;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al responder el PQRS: " + ex.Message);
            }
        }

        // Calendario
        public DateTime CalcularFechaVencimiento(DateTime fechaRadicacion, int diasHabiles, List<DateTime> festivos)
        {
            DateTime fechaActual = fechaRadicacion.Date;
            int contadorDias = diasHabiles;

            while (contadorDias > 0)
            {
                fechaActual = fechaActual.AddDays(1);

                // Ignorar sábados y domingos
                if (fechaActual.DayOfWeek == DayOfWeek.Saturday || fechaActual.DayOfWeek == DayOfWeek.Sunday)
                {
                    continue;
                }

                DateTime fechaActualDT = fechaActual;

                // Ignorar días festivos
                if (festivos.Contains(fechaActualDT))
                {
                    continue;
                }

                contadorDias--;
            }

            return DateTime.SpecifyKind(fechaActual, DateTimeKind.Utc);
        }
    }
}
