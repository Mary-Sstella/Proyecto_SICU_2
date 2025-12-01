using DAL;
using ENTITY;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BLL
{
    public class AuxiliarCarreraService
    {
        private readonly AuxiliarCarreraRepository auxiliarCarreraRepository;

        public AuxiliarCarreraService()
        {
            auxiliarCarreraRepository = new AuxiliarCarreraRepository();
        }

        public Response<AuxiliarCarrera> Insertar(AuxiliarCarrera auxiliarCarrera)
        {
            try
            {
                if (auxiliarCarrera == null)
                    return new Response<AuxiliarCarrera>(false, "Los datos son requeridos", null, null);

                auxiliarCarrera.Programa = NormalizarTexto(auxiliarCarrera.Programa);

                if (!string.IsNullOrWhiteSpace(auxiliarCarrera.CorreoInstitucional))
                    auxiliarCarrera.CorreoInstitucional = auxiliarCarrera.CorreoInstitucional.Trim().ToLower();

                return auxiliarCarreraRepository.Insertar(auxiliarCarrera);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarCarrera> Actualizar(AuxiliarCarrera auxiliarCarrera)
        {
            try
            {
                if (auxiliarCarrera == null)
                    return new Response<AuxiliarCarrera>(false, "Los datos son requeridos", null, null);

                if (auxiliarCarrera.IdAuxiliarCarrera <= 0)
                    return new Response<AuxiliarCarrera>(false, "El ID debe ser mayor a cero", null, null);

                auxiliarCarrera.Programa = NormalizarTexto(auxiliarCarrera.Programa);

                if (!string.IsNullOrWhiteSpace(auxiliarCarrera.CorreoInstitucional))
                    auxiliarCarrera.CorreoInstitucional = auxiliarCarrera.CorreoInstitucional.Trim().ToLower();

                return auxiliarCarreraRepository.Actualizar(auxiliarCarrera);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarCarrera> Eliminar(long id)
        {
            try
            {
                if (id <= 0)
                    return new Response<AuxiliarCarrera>(false, "El ID debe ser mayor a cero", null, null);

                return auxiliarCarreraRepository.Eliminar(id);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarCarrera> ObtenerPorId(long id)
        {
            try
            {
                if (id <= 0)
                    return new Response<AuxiliarCarrera>(false, "El ID debe ser mayor a cero", null, null);

                return auxiliarCarreraRepository.ObtenerPorId(id);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarCarrera> ObtenerTodos()
        {
            try
            {
                return auxiliarCarreraRepository.ObtenerTodos();
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarCarrera> BuscarPorDocumento(long documento)
        {
            try
            {
                if (documento <= 0)
                    return new Response<AuxiliarCarrera>(false, "El documento debe ser mayor a cero", null, null);

                return auxiliarCarreraRepository.BuscarPorDocumento(documento);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarCarrera> BuscarPorPrograma(string programa)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(programa))
                    return new Response<AuxiliarCarrera>(false, "El programa es requerido", null, null);

                return auxiliarCarreraRepository.BuscarPorPrograma(programa);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarCarrera> BuscarPorCorreo(string correo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(correo))
                    return new Response<AuxiliarCarrera>(false, "El correo es requerido", null, null);

                var resultado = auxiliarCarreraRepository.ObtenerTodos();
                if (!resultado.Exito)
                    return resultado;

                correo = correo.Trim().ToLower();
                var registrosEncontrados = resultado.DataList
                    .Where(e => !string.IsNullOrWhiteSpace(e.CorreoInstitucional) &&
                                e.CorreoInstitucional.ToLower().Contains(correo))
                    .ToList();

                if (registrosEncontrados.Count > 0)
                    return new Response<AuxiliarCarrera>(true, $"Se encontraron {registrosEncontrados.Count} registros", null, registrosEncontrados);
                else
                    return new Response<AuxiliarCarrera>(true, "No se encontraron registros con ese correo", null, registrosEncontrados);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarCarrera> BuscarPorDia(string dia)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dia))
                    return new Response<AuxiliarCarrera>(false, "El día es requerido", null, null);

                var resultado = auxiliarCarreraRepository.ObtenerTodos();
                if (!resultado.Exito)
                    return resultado;

                dia = dia.Trim().ToUpper();
                List<AuxiliarCarrera> registrosEncontrados = new List<AuxiliarCarrera>();

                switch (dia)
                {
                    case "LUNES":
                        registrosEncontrados = resultado.DataList.Where(e => e.Lunes?.ToUpper() == "SI").ToList();
                        break;
                    case "MARTES":
                        registrosEncontrados = resultado.DataList.Where(e => e.Martes?.ToUpper() == "SI").ToList();
                        break;
                    case "MIERCOLES":
                    case "MIÉRCOLES":
                        registrosEncontrados = resultado.DataList.Where(e => e.Miercoles?.ToUpper() == "SI").ToList();
                        break;
                    case "JUEVES":
                        registrosEncontrados = resultado.DataList.Where(e => e.Jueves?.ToUpper() == "SI").ToList();
                        break;
                    case "VIERNES":
                        registrosEncontrados = resultado.DataList.Where(e => e.Viernes?.ToUpper() == "SI").ToList();
                        break;
                    default:
                        return new Response<AuxiliarCarrera>(false, "Día no válido. Use: Lunes, Martes, Miércoles, Jueves o Viernes", null, null);
                }

                if (registrosEncontrados.Count > 0)
                    return new Response<AuxiliarCarrera>(true, $"Se encontraron {registrosEncontrados.Count} registros para {dia}", null, registrosEncontrados);
                else
                    return new Response<AuxiliarCarrera>(true, $"No se encontraron registros para {dia}", null, registrosEncontrados);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error: {ex.Message}", null, null);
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

        public async Task<Response<AuxiliarCarrera>> InsertarAsync(AuxiliarCarrera auxiliarCarrera)
        {
            return await auxiliarCarreraRepository.InsertarAsync(auxiliarCarrera);
        }

        public async Task<Response<AuxiliarCarrera>> ActualizarAsync(AuxiliarCarrera auxiliarCarrera)
        {
            return await auxiliarCarreraRepository.ActualizarAsync(auxiliarCarrera);
        }

        public async Task<Response<AuxiliarCarrera>> EliminarAsync(long id)
        {
            return await auxiliarCarreraRepository.EliminarAsync(id);
        }

        public async Task<Response<AuxiliarCarrera>> ObtenerPorIdAsync(long id)
        {
            return await auxiliarCarreraRepository.ObtenerPorIdAsync(id);
        }

        public async Task<Response<AuxiliarCarrera>> ObtenerTodosAsync()
        {
            return await auxiliarCarreraRepository.ObtenerTodosAsync();
        }

        public async Task<Response<AuxiliarCarrera>> BuscarPorDocumentoAsync(long documento)
        {
            return await auxiliarCarreraRepository.BuscarPorDocumentoAsync(documento);
        }

        public async Task<Response<AuxiliarCarrera>> BuscarPorProgramaAsync(string programa)
        {
            return await auxiliarCarreraRepository.BuscarPorProgramaAsync(programa);
        }

        public async Task<Response<AuxiliarCarrera>> BuscarPorCorreoAsync(string correo)
        {
            return await Task.Run(() => BuscarPorCorreo(correo));
        }

        public async Task<Response<AuxiliarCarrera>> BuscarPorDiaAsync(string dia)
        {
            return await Task.Run(() => BuscarPorDia(dia));
        }

        public async Task<Response<AuxiliarCarrera>> ProcesarCarrerasCompletoAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    using (OracleConnection conexion = Conection.GetInstancia().CrearConexion())
                    {
                        conexion.Open();

                        using (OracleCommand comando = new OracleCommand("PROCESAR_CARRERAS_COMPLETO", conexion))
                        {
                            comando.CommandType = System.Data.CommandType.StoredProcedure;
                            comando.CommandTimeout = 300; 

                            comando.ExecuteNonQuery();

                            return new Response<AuxiliarCarrera>(
                                true,
                                "Proceso completado exitosamente:\n\n" +
                                "Los programas y correos institucionales han sido\n" +
                                "actualizados en la tabla ESTUDIANTE.\n\n" +
                                "Los datos de AUXILIAR_CARRERA se han procesado correctamente.",
                                null,
                                null
                            );
                        }
                    }
                }
                catch (OracleException ex)
                {
                    return new Response<AuxiliarCarrera>(
                        false,
                        $"Error Oracle al procesar carreras [{ex.Number}]:\n{ex.Message}",
                        null,
                        null
                    );
                }
                catch (Exception ex)
                {
                    return new Response<AuxiliarCarrera>(
                        false,
                        $"Error al procesar carreras:\n{ex.Message}",
                        null,
                        null
                    );
                }
            });
        }
    }
}