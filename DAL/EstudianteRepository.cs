using ENTITY;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAL
{
    public class EstudianteRepository : BaseRepository, IRepository<Estudiante>
    {


        public Response<Estudiante> Insertar(Estudiante entidad)
        {
            try
            {
                var validacion = ValidarEntidadParaInsertar(entidad);
                if (!validacion.Exito)
                    return validacion;

                string sentencia = @"INSERT INTO ESTUDIANTE 
                    (id_estudiante, numero_identificacion, tipo_identificacion, nombres, apellidos, 
                     correo_personal, correo_institucional)
                    VALUES 
                    (estudiantes_seq.NEXTVAL, :numero_identificacion, :tipo_identificacion, :nombres, :apellidos, 
                     :correo_personal, :correo_institucional)";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    string tipoDoc = NormalizarTipoDocumento(entidad.TipoIdentificacion);

                    comando.Parameters.Add("numero_identificacion", OracleDbType.Decimal).Value = entidad.NumeroIdentificacion.Value;
                    comando.Parameters.Add("tipo_identificacion", OracleDbType.Varchar2, 10).Value = tipoDoc;
                    comando.Parameters.Add("nombres", OracleDbType.Varchar2, 50).Value = entidad.Nombres;
                    comando.Parameters.Add("apellidos", OracleDbType.Varchar2, 50).Value = entidad.Apellidos;

                    AgregarParametroOpcional(comando, "correo_personal", entidad.CorreoPersonal, 100);
                    AgregarParametroOpcional(comando, "correo_institucional", entidad.CorreoInstitucional, 100);

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<Estudiante>(true, "Estudiante insertado correctamente", entidad, null);
                    else
                        return new Response<Estudiante>(false, "No se pudo insertar el estudiante", null, null);
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1) 
                    return new Response<Estudiante>(false, $"El documento {entidad.NumeroIdentificacion} ya existe", null, null);

                return new Response<Estudiante>(false, $"Error Oracle: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<Estudiante> Actualizar(Estudiante entidad)
        {
            try
            {
                var validacion = ValidarEntidadParaActualizar(entidad);
                if (!validacion.Exito)
                    return validacion;

                string sentencia = @"UPDATE ESTUDIANTE SET 
                    nombres = :nombres, 
                    apellidos = :apellidos, 
                    correo_personal = :correo_personal, 
                    correo_institucional = :correo_institucional
                    WHERE id_estudiante = :id_estudiante";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("nombres", OracleDbType.Varchar2).Value = entidad.Nombres;
                    comando.Parameters.Add("apellidos", OracleDbType.Varchar2).Value = entidad.Apellidos;

                    AgregarParametroOpcional(comando, "correo_personal", entidad.CorreoPersonal);
                    AgregarParametroOpcional(comando, "correo_institucional", entidad.CorreoInstitucional);

                    comando.Parameters.Add("id_estudiante", OracleDbType.Int64).Value = entidad.IdEstudiante;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<Estudiante>(true, "Estudiante actualizado correctamente", entidad, null);
                    else
                        return new Response<Estudiante>(false, "No se encontró el estudiante para actualizar", null, null);
                }
            }
            catch (OracleException ex)
            {
                return new Response<Estudiante>(false, $"Error Oracle: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<Estudiante> Eliminar(int id)
        {
            try
            {
                if (id <= 0)
                    return new Response<Estudiante>(false, "El ID debe ser mayor a cero", null, null);

                string sentencia = "DELETE FROM ESTUDIANTE WHERE id_estudiante = :id_estudiante";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int64).Value = id;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<Estudiante>(true, "Estudiante eliminado correctamente", null, null);
                    else
                        return new Response<Estudiante>(false, "No se encontró el estudiante con el ID especificado", null, null);
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292) 
                    return new Response<Estudiante>(false, "No se puede eliminar: el estudiante tiene registros asociados", null, null);

                return new Response<Estudiante>(false, $"Error Oracle: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<Estudiante> ObtenerPorId(int id)
        {
            try
            {
                if (id <= 0)
                    return new Response<Estudiante>(false, "El ID debe ser mayor a cero", null, null);

                string sentencia = @"SELECT 
                                    id_estudiante, numero_identificacion, tipo_identificacion, 
                                    nombres, apellidos, correo_personal, correo_institucional, programa,
                                    estado, contador_inasistencias, limite_inasistencias,
                                    fecha_ultima_inasistencia
                                    FROM ESTUDIANTE
                                    WHERE id_estudiante = :id_estudiante"; 

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int64).Value = id;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Estudiante estudiante = MapearEstudiante(reader);
                            return new Response<Estudiante>(true, "Estudiante encontrado", estudiante, null);
                        }
                        else
                        {
                            return new Response<Estudiante>(false, "No se encontró el estudiante con el ID especificado", null, null);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<Estudiante>(false, $"Error Oracle: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<Estudiante> ObtenerTodos()
        {
            try
            {
                IList<Estudiante> listaEstudiantes = new List<Estudiante>();

                string sentencia = @"SELECT 
                                    id_estudiante, numero_identificacion, tipo_identificacion, 
                                    nombres, apellidos, correo_personal, correo_institucional, programa,
                                    estado, contador_inasistencias, limite_inasistencias,
                                    fecha_ultima_inasistencia
                                    FROM ESTUDIANTE
                                    ORDER BY apellidos, nombres";  

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaEstudiantes.Add(MapearEstudiante(reader));
                        }
                    }
                }

                if (listaEstudiantes.Count > 0)
                    return new Response<Estudiante>(true, $"Se encontraron {listaEstudiantes.Count} estudiantes", null, listaEstudiantes);
                else
                    return new Response<Estudiante>(true, "No hay estudiantes registrados", null, listaEstudiantes);
            }
            catch (OracleException ex)
            {
                return new Response<Estudiante>(false, $"Error Oracle: {ex.Message}", null, null);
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
                if (documento <= 0)
                    return new Response<Estudiante>(false, "El documento es requerido", null, null);

                string sentencia = @"SELECT id_estudiante, numero_identificacion, tipo_identificacion, nombres, apellidos, 
                    correo_personal, correo_institucional, programa
                    FROM ESTUDIANTE 
                    WHERE numero_identificacion = :documento";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("documento", OracleDbType.Decimal).Value = documento;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Estudiante estudiante = MapearEstudiante(reader);
                            return new Response<Estudiante>(true, "Estudiante encontrado", estudiante, null);
                        }
                        else
                        {
                            return new Response<Estudiante>(false, "No se encontró el estudiante con ese documento", null, null);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<Estudiante>(false, $"Error Oracle: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error: {ex.Message}", null, null);
            }
        }

        private Estudiante MapearEstudiante(OracleDataReader reader)
        {
            return new Estudiante
            {
                IdEstudiante = Convert.ToInt64(reader["id_estudiante"]),
                NumeroIdentificacion = reader["numero_identificacion"] == DBNull.Value
                    ? (long?)null
                    : Convert.ToInt64(reader["numero_identificacion"]),
                TipoIdentificacion = reader["tipo_identificacion"]?.ToString() ?? "",
                Nombres = reader["nombres"]?.ToString() ?? "",
                Apellidos = reader["apellidos"]?.ToString() ?? "",
                CorreoPersonal = LeerCampoOpcional(reader, "correo_personal"),
                CorreoInstitucional = LeerCampoOpcional(reader, "correo_institucional"),
                Programa = LeerCampoOpcional(reader, "programa"),

                // ✅ NUEVOS CAMPOS (sin comentario_estado)
                Estado = LeerCampoOpcional(reader, "estado") ?? "ACTIVO",
                ContadorInasistencias = reader["contador_inasistencias"] == DBNull.Value
                    ? 0
                    : Convert.ToInt32(reader["contador_inasistencias"]),
                LimiteInasistencias = reader["limite_inasistencias"] == DBNull.Value
                    ? 3
                    : Convert.ToInt32(reader["limite_inasistencias"]),
                FechaUltimaInasistencia = reader["fecha_ultima_inasistencia"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["fecha_ultima_inasistencia"])
            };
        }

        public Response<Estudiante> ActualizarEstado(long idEstudiante, string nuevoEstado)
        {
            try
            {
                if (idEstudiante <= 0)
                    return new Response<Estudiante>(false, "ID inválido", null, null);

                string sentencia = @"UPDATE ESTUDIANTE 
            SET estado = :estado
            WHERE id_estudiante = :id_estudiante"; 

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("estado", OracleDbType.Varchar2).Value = nuevoEstado.ToUpper();
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int64).Value = idEstudiante;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<Estudiante>(true, "Estado actualizado correctamente", null, null);
                    else
                        return new Response<Estudiante>(false, "No se encontró el estudiante", null, null);
                }
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error: {ex.Message}", null, null);
            }
        }
        public Response<Estudiante> ReiniciarContadorInasistencias(long idEstudiante)
        {
            try
            {
                string sentencia = @"UPDATE ESTUDIANTE 
            SET contador_inasistencias = 0,
                estado = 'ACTIVO'
            WHERE id_estudiante = :id_estudiante"; 

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int64).Value = idEstudiante;
                    conexion.Open();

                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<Estudiante>(true, "Contador reiniciado", null, null);
                    else
                        return new Response<Estudiante>(false, "No se encontró el estudiante", null, null);
                }
            }
            catch (Exception ex)
            {
                return new Response<Estudiante>(false, $"Error: {ex.Message}", null, null);
            }
        }

        private string LeerCampoOpcional(OracleDataReader reader, string nombreCampo)
        {
            return reader[nombreCampo] == DBNull.Value ? "" : reader[nombreCampo].ToString();
        }

        private string NormalizarTipoDocumento(string tipoCompleto)
        {
            if (string.IsNullOrWhiteSpace(tipoCompleto))
                return "CC";

            string tipo = tipoCompleto.Trim().ToUpper();

            if (tipo.Contains("CÉDULA") || tipo.Contains("CEDULA") ||
                tipo.Contains("CIUDADANÍA") || tipo.Contains("CIUDADANIA") || tipo == "CC")
                return "CC";

            if (tipo.Contains("TARJETA") || tipo.Contains("IDENTIDAD") || tipo == "TI")
                return "TI";

            if (tipo.Contains("EXTRANJERÍA") || tipo.Contains("EXTRANJERIA") || tipo == "CE")
                return "CE";

            return "CC";
        }

        private void AgregarParametroOpcional(OracleCommand comando, string nombreParametro, string valor, int? tamano = null)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                comando.Parameters.Add(nombreParametro, OracleDbType.Varchar2).Value = DBNull.Value;
            }
            else
            {
                if (tamano.HasValue)
                    comando.Parameters.Add(nombreParametro, OracleDbType.Varchar2, tamano.Value).Value = valor;
                else
                    comando.Parameters.Add(nombreParametro, OracleDbType.Varchar2).Value = valor;
            }
        }

        private Response<Estudiante> ValidarEntidadParaInsertar(Estudiante entidad)
        {
            if (entidad == null)
                return new Response<Estudiante>(false, "Los datos del estudiante son requeridos", null, null);

            if (!entidad.NumeroIdentificacion.HasValue || entidad.NumeroIdentificacion.Value <= 0)
                return new Response<Estudiante>(false, "El documento es requerido y debe ser mayor a cero", null, null);

            if (string.IsNullOrWhiteSpace(entidad.Nombres))
                return new Response<Estudiante>(false, "Los nombres son requeridos", null, null);

            if (string.IsNullOrWhiteSpace(entidad.Apellidos))
                return new Response<Estudiante>(false, "Los apellidos son requeridos", null, null);

            // ✅ Ya no llamamos a ExisteDocumento(), Oracle lo maneja con constraint
            return new Response<Estudiante>(true, "", null, null);
        }

        private Response<Estudiante> ValidarEntidadParaActualizar(Estudiante entidad)
        {
            if (entidad == null || entidad.IdEstudiante <= 0)
                return new Response<Estudiante>(false, "Datos inválidos para actualizar", null, null);

            if (string.IsNullOrWhiteSpace(entidad.Nombres))
                return new Response<Estudiante>(false, "Los nombres son requeridos", null, null);

            if (string.IsNullOrWhiteSpace(entidad.Apellidos))
                return new Response<Estudiante>(false, "Los apellidos son requeridos", null, null);

            return new Response<Estudiante>(true, "", null, null);
        }


        public async Task<Response<Estudiante>> InsertarAsync(Estudiante entidad)
        {
            return await Task.Run(() => Insertar(entidad));
        }

        public async Task<Response<Estudiante>> ActualizarAsync(Estudiante entidad)
        {
            return await Task.Run(() => Actualizar(entidad));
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
            return await Task.Run(() => ObtenerTodos());
        }

        public async Task<Response<Estudiante>> BuscarPorDocumentoAsync(long documento)
        {
            return await Task.Run(() => BuscarPorDocumento(documento));
        }
    }
}