using DAL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BLL
{
    public class AuxiliarBeneficiadosService
    {
        private readonly AuxiliarBeneficiadosRepository auxiliarRepository;

        public AuxiliarBeneficiadosService()
        {
            auxiliarRepository = new AuxiliarBeneficiadosRepository();
        }

        public Response<AuxiliarBeneficiados> Insertar(AuxiliarBeneficiados auxiliar)
        {
            try
            {
                if (auxiliar == null)
                    return new Response<AuxiliarBeneficiados>(false, "Los datos del estudiante son requeridos", null, null);

                // Normalizar datos
                auxiliar.Nombre = NormalizarTexto(auxiliar.Nombre);
                auxiliar.Apellidos = NormalizarTexto(auxiliar.Apellidos);

                if (string.IsNullOrWhiteSpace(auxiliar.TipoIdentificacion))
                    auxiliar.TipoIdentificacion = "CC";

                if (!string.IsNullOrWhiteSpace(auxiliar.CorreoPersonal))
                    auxiliar.CorreoPersonal = auxiliar.CorreoPersonal.Trim().ToLower();

                if (!string.IsNullOrWhiteSpace(auxiliar.CorreoInstitucional))
                    auxiliar.CorreoInstitucional = auxiliar.CorreoInstitucional.Trim().ToLower();

                return auxiliarRepository.Insertar(auxiliar);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarBeneficiados> Actualizar(AuxiliarBeneficiados auxiliar)
        {
            try
            {
                if (auxiliar == null)
                    return new Response<AuxiliarBeneficiados>(false, "Los datos del estudiante son requeridos", null, null);

                if (!auxiliar.IdEstudiante.HasValue || auxiliar.IdEstudiante.Value <= 0)
                    return new Response<AuxiliarBeneficiados>(false, "El ID del estudiante debe ser mayor a cero", null, null);

                auxiliar.Nombre = NormalizarTexto(auxiliar.Nombre);
                auxiliar.Apellidos = NormalizarTexto(auxiliar.Apellidos);

                if (!string.IsNullOrWhiteSpace(auxiliar.CorreoPersonal))
                    auxiliar.CorreoPersonal = auxiliar.CorreoPersonal.Trim().ToLower();

                if (!string.IsNullOrWhiteSpace(auxiliar.CorreoInstitucional))
                    auxiliar.CorreoInstitucional = auxiliar.CorreoInstitucional.Trim().ToLower();

                return auxiliarRepository.Actualizar(auxiliar);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarBeneficiados> Eliminar(long id)
        {
            try
            {
                if (id <= 0)
                    return new Response<AuxiliarBeneficiados>(false, "El ID del estudiante debe ser mayor a cero", null, null);

                return auxiliarRepository.Eliminar(id);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarBeneficiados> ObtenerPorId(long id)
        {
            try
            {
                if (id <= 0)
                    return new Response<AuxiliarBeneficiados>(false, "El ID del estudiante debe ser mayor a cero", null, null);

                return auxiliarRepository.ObtenerPorId(id);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarBeneficiados> ObtenerTodos()
        {
            try
            {
                return auxiliarRepository.ObtenerTodos();
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarBeneficiados> BuscarPorDocumento(long documento)
        {
            try
            {
                if (documento <= 0)
                    return new Response<AuxiliarBeneficiados>(false, "El documento debe ser mayor a cero", null, null);

                return auxiliarRepository.BuscarPorDocumento(documento);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarBeneficiados> BuscarPorNombre(string termino)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(termino))
                    return new Response<AuxiliarBeneficiados>(false, "El término de búsqueda es requerido", null, null);

                var resultado = auxiliarRepository.ObtenerTodos();
                if (!resultado.Exito)
                    return resultado;

                termino = termino.Trim().ToLower();
                var estudiantesEncontrados = resultado.DataList
                    .Where(e =>
                        e.Nombre.ToLower().Contains(termino) ||
                        e.Apellidos.ToLower().Contains(termino) ||
                        e.NombreCompleto.ToLower().Contains(termino))
                    .ToList();

                if (estudiantesEncontrados.Count > 0)
                    return new Response<AuxiliarBeneficiados>(true, $"Se encontraron {estudiantesEncontrados.Count} estudiantes", null, estudiantesEncontrados);
                else
                    return new Response<AuxiliarBeneficiados>(true, "No se encontraron estudiantes con ese término", null, estudiantesEncontrados);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarBeneficiados> BuscarPorTipoDocumento(string tipoDocumento)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tipoDocumento))
                    return new Response<AuxiliarBeneficiados>(false, "El tipo de documento es requerido", null, null);

                var resultado = auxiliarRepository.ObtenerTodos();
                if (!resultado.Exito)
                    return resultado;

                tipoDocumento = tipoDocumento.Trim().ToUpper();
                var estudiantesEncontrados = resultado.DataList
                    .Where(e => e.TipoIdentificacion?.ToUpper() == tipoDocumento)
                    .ToList();

                if (estudiantesEncontrados.Count > 0)
                    return new Response<AuxiliarBeneficiados>(true, $"Se encontraron {estudiantesEncontrados.Count} estudiantes con tipo de documento {tipoDocumento}", null, estudiantesEncontrados);
                else
                    return new Response<AuxiliarBeneficiados>(true, $"No se encontraron estudiantes con tipo de documento {tipoDocumento}", null, estudiantesEncontrados);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarBeneficiados> BuscarPorCorreo(string correo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(correo))
                    return new Response<AuxiliarBeneficiados>(false, "El correo es requerido", null, null);

                var resultado = auxiliarRepository.ObtenerTodos();
                if (!resultado.Exito)
                    return resultado;

                correo = correo.Trim().ToLower();
                var estudiantesEncontrados = resultado.DataList
                    .Where(e =>
                        (!string.IsNullOrWhiteSpace(e.CorreoPersonal) && e.CorreoPersonal.ToLower().Contains(correo)) ||
                        (!string.IsNullOrWhiteSpace(e.CorreoInstitucional) && e.CorreoInstitucional.ToLower().Contains(correo)))
                    .ToList();

                if (estudiantesEncontrados.Count > 0)
                    return new Response<AuxiliarBeneficiados>(true, $"Se encontraron {estudiantesEncontrados.Count} estudiantes", null, estudiantesEncontrados);
                else
                    return new Response<AuxiliarBeneficiados>(true, "No se encontraron estudiantes con ese correo", null, estudiantesEncontrados);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public bool ValidarCorreoElectronico(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
                return false;

            try
            {
                string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return Regex.IsMatch(correo, patron, RegexOptions.IgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private string NormalizarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return texto;

            texto = texto.Trim();

            var palabras = texto.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < palabras.Length; i++)
            {
                if (palabras[i].Length > 0)
                {
                    palabras[i] = char.ToUpper(palabras[i][0]) + palabras[i].Substring(1).ToLower();
                }
            }

            return string.Join(" ", palabras);
        }

        public void LimpiarTablaAuxiliar()
        {
            auxiliarRepository.LimpiarTablaAuxiliar();
        }

        public async Task<Response<AuxiliarBeneficiados>> InsertarAsync(AuxiliarBeneficiados auxiliar)
        {
            return await Task.Run(() => Insertar(auxiliar));
        }

        public async Task<Response<AuxiliarBeneficiados>> ActualizarAsync(AuxiliarBeneficiados auxiliar)
        {
            return await Task.Run(() => Actualizar(auxiliar));
        }

        public async Task<Response<AuxiliarBeneficiados>> EliminarAsync(long id)
        {
            return await Task.Run(() => Eliminar(id));
        }

        public async Task<Response<AuxiliarBeneficiados>> ObtenerPorIdAsync(long id)
        {
            return await Task.Run(() => ObtenerPorId(id));
        }

        public async Task<Response<AuxiliarBeneficiados>> ObtenerTodosAsync()
        {
            return await auxiliarRepository.ObtenerTodosAsync();
        }

        public async Task<Response<AuxiliarBeneficiados>> BuscarPorDocumentoAsync(long documento)
        {
            return await Task.Run(() => BuscarPorDocumento(documento));
        }

        public async Task<Response<AuxiliarBeneficiados>> BuscarPorNombreAsync(string termino)
        {
            return await Task.Run(() => BuscarPorNombre(termino));
        }
        public async Task<Response<AuxiliarBeneficiados>> InsertarDesdeExcelAsync(AuxiliarBeneficiados auxiliarBeneficiados)
        {
            return await InsertarAsync(auxiliarBeneficiados);
        }

        public async Task<Response<AuxiliarBeneficiados>> ObtenerTodosDesdeExcelAsync()
        {
            return await ObtenerTodosAsync();
        }

        public Response<string> ProcesarBeneficiadosCompleto(DateTime fechaInicio, DateTime fechaFin, int limiteInasistencias)  
        {
            try
            {
                if (fechaInicio >= fechaFin)
                {
                    return new Response<string>(false, "La fecha de inicio debe ser menor a la fecha de fin", null, null);
                }

                if (limiteInasistencias <= 0 || limiteInasistencias > 20)
                {
                    return new Response<string>(false, "El límite de inasistencias debe estar entre 1 y 20", null, null);
                }

                return auxiliarRepository.ProcesarBeneficiadosCompleto(fechaInicio, fechaFin, limiteInasistencias);
            }
            catch (Exception ex)
            {
                return new Response<string>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public async Task<Response<string>> ProcesarBeneficiadosCompletoAsync(DateTime fechaInicio, DateTime fechaFin, int limiteInasistencias) 
        {
            return await Task.Run(() => ProcesarBeneficiadosCompleto(fechaInicio, fechaFin, limiteInasistencias));
        }
    }
}