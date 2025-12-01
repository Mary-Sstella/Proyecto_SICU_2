using DAL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BLL
{
    public class EstudianteService
    {
        private readonly EstudianteRepository _estudianteRepository;
        public EstudianteService()
        {
            _estudianteRepository = new EstudianteRepository();
        }
        public EstudianteService(EstudianteRepository estudianteRepository)
        {
            _estudianteRepository = estudianteRepository ?? throw new ArgumentNullException(nameof(estudianteRepository));
        }
        public Response<Estudiante> Insertar(Estudiante estudiante)
        {
            try
            {
                var validacion = ValidarEstudianteParaInsertar(estudiante);
                if (!validacion.Exito)
                    return validacion;
                estudiante.Nombres = ValidationHelper.NormalizarTexto(estudiante.Nombres);
                estudiante.Apellidos = ValidationHelper.NormalizarTexto(estudiante.Apellidos);

                if (string.IsNullOrWhiteSpace(estudiante.TipoIdentificacion))
                    estudiante.TipoIdentificacion = "CC";

                if (!string.IsNullOrWhiteSpace(estudiante.CorreoPersonal))
                    estudiante.CorreoPersonal = ValidationHelper.NormalizarCorreo(estudiante.CorreoPersonal);

                if (!string.IsNullOrWhiteSpace(estudiante.CorreoInstitucional))
                    estudiante.CorreoInstitucional = ValidationHelper.NormalizarCorreo(estudiante.CorreoInstitucional);

                return _estudianteRepository.Insertar(estudiante);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<Estudiante> Actualizar(Estudiante estudiante)
        {
            try
            {
                var validacion = ValidarEstudianteParaActualizar(estudiante);
                if (!validacion.Exito)
                    return validacion;

                estudiante.Nombres = ValidationHelper.NormalizarTexto(estudiante.Nombres);
                estudiante.Apellidos = ValidationHelper.NormalizarTexto(estudiante.Apellidos);

                if (!string.IsNullOrWhiteSpace(estudiante.CorreoPersonal))
                    estudiante.CorreoPersonal = ValidationHelper.NormalizarCorreo(estudiante.CorreoPersonal);

                if (!string.IsNullOrWhiteSpace(estudiante.CorreoInstitucional))
                    estudiante.CorreoInstitucional = ValidationHelper.NormalizarCorreo(estudiante.CorreoInstitucional);

                return _estudianteRepository.Actualizar(estudiante);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<Estudiante> Eliminar(int id)
        {
            try
            {
                if (!ValidationHelper.ValidarId(id))
                    return new Response<Estudiante>(false, "El ID del estudiante debe ser mayor a cero", null, null);

                return _estudianteRepository.Eliminar(id);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<Estudiante> ObtenerPorId(int id)
        {
            try
            {
                if (!ValidationHelper.ValidarId(id))
                    return new Response<Estudiante>(false, "El ID del estudiante debe ser mayor a cero", null, null);

                return _estudianteRepository.ObtenerPorId(id);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<Estudiante> ObtenerTodos()
        {
            try
            {
                return _estudianteRepository.ObtenerTodos();
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<Estudiante> ObtenerEstudiantesActivos()
        {
            try
            {
                var resultado = _estudianteRepository.ObtenerTodos();

                if (resultado.Exito && resultado.DataList != null)
                {
                    var estudiantesActivos = resultado.DataList
                        .Where(e => e.NumeroIdentificacion.HasValue && e.NumeroIdentificacion.Value > 0)
                        .ToList();

                    return new Response<Estudiante>(true,
                        $"Se encontraron {estudiantesActivos.Count} estudiantes activos",
                        null,
                        estudiantesActivos);
                }
                else
                {
                    return new Response<Estudiante>(true, "No hay estudiantes activos", null, new List<Estudiante>());
                }
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error: {ex.Message}", null, null);
            }
        }
        public Response<Estudiante> BuscarPorDocumento(long documento)
        {
            try
            {
                if (!ValidationHelper.ValidarDocumento(documento))
                    return new Response<Estudiante>(false, "El documento debe ser mayor a cero", null, null);

                return _estudianteRepository.BuscarPorDocumento(documento);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<Estudiante> BuscarPorNombre(string termino)
        {
            try
            {
                if (!ValidationHelper.ValidarTextoRequerido(termino))
                    return new Response<Estudiante>(false, "El término de búsqueda es requerido", null, null);

                var resultado = _estudianteRepository.ObtenerTodos();
                if (!resultado.Exito)
                    return resultado;

                termino = termino.Trim().ToLower();
                var estudiantesEncontrados = resultado.DataList
                    .Where(e =>
                        e.Nombres.ToLower().Contains(termino) ||
                        e.Apellidos.ToLower().Contains(termino) ||
                        e.NombreCompleto.ToLower().Contains(termino))
                    .ToList();

                if (estudiantesEncontrados.Count > 0)
                    return new Response<Estudiante>(true, $"Se encontraron {estudiantesEncontrados.Count} estudiantes", null, estudiantesEncontrados);
                else
                    return new Response<Estudiante>(true, "No se encontraron estudiantes con ese término", null, estudiantesEncontrados);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<Estudiante> BuscarPorTipoDocumento(string tipoDocumento)
        {
            try
            {
                if (!ValidationHelper.ValidarTextoRequerido(tipoDocumento))
                    return new Response<Estudiante>(false, "El tipo de documento es requerido", null, null);

                var resultado = _estudianteRepository.ObtenerTodos();
                if (!resultado.Exito)
                    return resultado;

                tipoDocumento = tipoDocumento.Trim().ToUpper();
                var estudiantesEncontrados = resultado.DataList
                    .Where(e => e.TipoIdentificacion?.ToUpper() == tipoDocumento)
                    .ToList();

                if (estudiantesEncontrados.Count > 0)
                    return new Response<Estudiante>(true, $"Se encontraron {estudiantesEncontrados.Count} estudiantes con tipo de documento {tipoDocumento}", null, estudiantesEncontrados);
                else
                    return new Response<Estudiante>(true, $"No se encontraron estudiantes con tipo de documento {tipoDocumento}", null, estudiantesEncontrados);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<Estudiante> BuscarPorCorreo(string correo)
        {
            try
            {
                if (!ValidationHelper.ValidarTextoRequerido(correo))
                    return new Response<Estudiante>(false, "El correo es requerido", null, null);

                var resultado = _estudianteRepository.ObtenerTodos();
                if (!resultado.Exito)
                    return resultado;

                correo = correo.Trim().ToLower();
                var estudiantesEncontrados = resultado.DataList
                    .Where(e =>
                        (!string.IsNullOrWhiteSpace(e.CorreoPersonal) && e.CorreoPersonal.ToLower().Contains(correo)) ||
                        (!string.IsNullOrWhiteSpace(e.CorreoInstitucional) && e.CorreoInstitucional.ToLower().Contains(correo)))
                    .ToList();

                if (estudiantesEncontrados.Count > 0)
                    return new Response<Estudiante>(true, $"Se encontraron {estudiantesEncontrados.Count} estudiantes", null, estudiantesEncontrados);
                else
                    return new Response<Estudiante>(true, "No se encontraron estudiantes con ese correo", null, estudiantesEncontrados);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error: {ex.Message}", null, null);
            }
        }
        public bool ValidarCorreoElectronico(string correo)
        {
            return ValidationHelper.ValidarCorreoElectronico(correo);
        }
        private Response<Estudiante> ValidarEstudianteParaInsertar(Estudiante estudiante)
        {
            if (estudiante == null)
                return new Response<Estudiante>(false, "Los datos del estudiante son requeridos", null, null);

            if (!ValidationHelper.ValidarDocumento(estudiante.NumeroIdentificacion))
                return new Response<Estudiante>(false, "El documento es requerido y debe ser mayor a cero", null, null);

            if (!ValidationHelper.ValidarTextoRequerido(estudiante.Nombres))
                return new Response<Estudiante>(false, "Los nombres son requeridos", null, null);

            if (!ValidationHelper.ValidarTextoRequerido(estudiante.Apellidos))
                return new Response<Estudiante>(false, "Los apellidos son requeridos", null, null);

            // Validar formato de correo si viene informado
            if (!string.IsNullOrWhiteSpace(estudiante.CorreoPersonal) &&
                !ValidationHelper.ValidarCorreoElectronico(estudiante.CorreoPersonal))
                return new Response<Estudiante>(false, "El formato del correo personal no es válido", null, null);

            if (!string.IsNullOrWhiteSpace(estudiante.CorreoInstitucional) &&
                !ValidationHelper.ValidarCorreoElectronico(estudiante.CorreoInstitucional))
                return new Response<Estudiante>(false, "El formato del correo institucional no es válido", null, null);

            return new Response<Estudiante>(true, "", null, null);
        }
        private Response<Estudiante> ValidarEstudianteParaActualizar(Estudiante estudiante)
        {
            if (estudiante == null || !ValidationHelper.ValidarId(estudiante.IdEstudiante))
                return new Response<Estudiante>(false, "Datos inválidos para actualizar", null, null);

            if (!ValidationHelper.ValidarTextoRequerido(estudiante.Nombres))
                return new Response<Estudiante>(false, "Los nombres son requeridos", null, null);

            if (!ValidationHelper.ValidarTextoRequerido(estudiante.Apellidos))
                return new Response<Estudiante>(false, "Los apellidos son requeridos", null, null);

            // Validar formato de correo si viene informado
            if (!string.IsNullOrWhiteSpace(estudiante.CorreoPersonal) &&
                !ValidationHelper.ValidarCorreoElectronico(estudiante.CorreoPersonal))
                return new Response<Estudiante>(false, "El formato del correo personal no es válido", null, null);

            if (!string.IsNullOrWhiteSpace(estudiante.CorreoInstitucional) &&
                !ValidationHelper.ValidarCorreoElectronico(estudiante.CorreoInstitucional))
                return new Response<Estudiante>(false, "El formato del correo institucional no es válido", null, null);

            return new Response<Estudiante>(true, "", null, null);
        }
        public async Task<Response<Estudiante>> InsertarAsync(Estudiante estudiante)
        {
            return await Task.Run(() => Insertar(estudiante));
        }

        public async Task<Response<Estudiante>> ActualizarAsync(Estudiante estudiante)
        {
            return await Task.Run(() => Actualizar(estudiante));
        }

        public async Task<Response<Estudiante>> EliminarAsync(int id)
        {
            return await Task.Run(() => Eliminar(id));
        }

        public async Task<Response<Estudiante>> ObtenerPorIdAsync(int id)
        {
            return await Task.Run(() => ObtenerPorId(id));
        }

        public async Task<Response<Estudiante>> ObtenerTodosAsync()
        {
            return await _estudianteRepository.ObtenerTodosAsync();
        }

        public async Task<Response<Estudiante>> BuscarPorDocumentoAsync(long documento)
        {
            return await _estudianteRepository.BuscarPorDocumentoAsync(documento);
        }

        public async Task<Response<Estudiante>> BuscarPorNombreAsync(string termino)
        {
            return await Task.Run(() => BuscarPorNombre(termino));
        }
    }
}