using ENTITY;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace DAL
{
    public class AuxiliarBeneficiadosRepository
    {
        public Response<AuxiliarBeneficiados> Insertar(AuxiliarBeneficiados entidad)
        {
            try
            {
                if (entidad == null)
                    return new Response<AuxiliarBeneficiados>(false, "Los datos del estudiante son requeridos", null, null);

                if (!entidad.NumeroIdentificacion.HasValue || entidad.NumeroIdentificacion.Value <= 0)
                    return new Response<AuxiliarBeneficiados>(false, "El documento es requerido", null, null);

                if (string.IsNullOrWhiteSpace(entidad.Nombre))
                    return new Response<AuxiliarBeneficiados>(false, "Los nombres son requeridos", null, null);

                if (string.IsNullOrWhiteSpace(entidad.Apellidos))
                    return new Response<AuxiliarBeneficiados>(false, "Los apellidos son requeridos", null, null);

                if (string.IsNullOrWhiteSpace(entidad.CorreoPersonal))
                    return new Response<AuxiliarBeneficiados>(false, "El correo personal es requerido", null, null);
                string sentencia = @"INSERT INTO AUXILIAR_BENEFICIADOS
            (numero_identificacion, tipo_identificacion, nombre, apellidos, 
             correo_personal, correo_institucional, lunes, martes, miercoles, jueves, viernes)
            VALUES 
            (:numero_identificacion, :tipo_identificacion, :nombre, :apellidos, 
             :correo_personal, :correo_institucional, :lunes, :martes, :miercoles, :jueves, :viernes)";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    string tipoDoc = ObtenerTipoDocumentoValido(entidad.TipoIdentificacion);
                    string lunes = ConvertirSiNoCompleto(entidad.Lunes);
                    string martes = ConvertirSiNoCompleto(entidad.Martes);
                    string miercoles = ConvertirSiNoCompleto(entidad.Miercoles);
                    string jueves = ConvertirSiNoCompleto(entidad.Jueves);
                    string viernes = ConvertirSiNoCompleto(entidad.Viernes);

                    comando.Parameters.Add("numero_identificacion", OracleDbType.Decimal).Value = entidad.NumeroIdentificacion.Value;
                    comando.Parameters.Add("tipo_identificacion", OracleDbType.Varchar2, 10).Value = tipoDoc;
                    comando.Parameters.Add("nombre", OracleDbType.Varchar2, 50).Value = entidad.Nombre;
                    comando.Parameters.Add("apellidos", OracleDbType.Varchar2, 50).Value = entidad.Apellidos;

                    if (string.IsNullOrWhiteSpace(entidad.CorreoPersonal))
                        comando.Parameters.Add("correo_personal", OracleDbType.Varchar2).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("correo_personal", OracleDbType.Varchar2, 100).Value = entidad.CorreoPersonal;

                    if (string.IsNullOrWhiteSpace(entidad.CorreoInstitucional))
                        comando.Parameters.Add("correo_institucional", OracleDbType.Varchar2).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("correo_institucional", OracleDbType.Varchar2, 100).Value = entidad.CorreoInstitucional;

                    comando.Parameters.Add("lunes", OracleDbType.Varchar2, 2).Value = lunes;
                    comando.Parameters.Add("martes", OracleDbType.Varchar2, 2).Value = martes;
                    comando.Parameters.Add("miercoles", OracleDbType.Varchar2, 2).Value = miercoles;
                    comando.Parameters.Add("jueves", OracleDbType.Varchar2, 2).Value = jueves;
                    comando.Parameters.Add("viernes", OracleDbType.Varchar2, 2).Value = viernes;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<AuxiliarBeneficiados>(true, "Estudiante insertado correctamente", entidad, null);
                    else
                        return new Response<AuxiliarBeneficiados>(false, "No se pudo insertar el estudiante", null, null);
                }
            }
            catch (OracleException ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error Oracle [{ex.Number}]: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public void LimpiarTablaAuxiliar()
        {
            try
            {
                string sentencia = "DELETE FROM AUXILIAR_BENEFICIADOS";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
            catch (OracleException ex)
            {
                throw new Exception($"Error al limpiar tabla auxiliar: {ex.Message}", ex);
            }
        }

        public Response<AuxiliarBeneficiados> Actualizar(AuxiliarBeneficiados entidad)
        {
            try
            {
                if (entidad == null || !entidad.IdEstudiante.HasValue || entidad.IdEstudiante.Value <= 0)
                    return new Response<AuxiliarBeneficiados>(false, "Datos inválidos para actualizar", null, null);

                if (string.IsNullOrWhiteSpace(entidad.Nombre))
                    return new Response<AuxiliarBeneficiados>(false, "Los nombres son requeridos", null, null);

                if (string.IsNullOrWhiteSpace(entidad.Apellidos))
                    return new Response<AuxiliarBeneficiados>(false, "Los apellidos son requeridos", null, null);

                string sentencia = @"UPDATE AUXILIAR_BENEFICIADOS SET 
                    nombre = :nombre, 
                    apellidos = :apellidos, 
                    correo_personal = :correo_personal, 
                    correo_institucional = :correo_institucional,
                    lunes = :lunes,
                    martes = :martes,
                    miercoles = :miercoles,
                    jueves = :jueves,
                    viernes = :viernes
                    WHERE id_estudiante = :id_estudiante";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("nombre", OracleDbType.Varchar2).Value = entidad.Nombre;
                    comando.Parameters.Add("apellidos", OracleDbType.Varchar2).Value = entidad.Apellidos;

                    if (string.IsNullOrWhiteSpace(entidad.CorreoPersonal))
                        comando.Parameters.Add("correo_personal", OracleDbType.Varchar2).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("correo_personal", OracleDbType.Varchar2).Value = entidad.CorreoPersonal;

                    if (string.IsNullOrWhiteSpace(entidad.CorreoInstitucional))
                        comando.Parameters.Add("correo_institucional", OracleDbType.Varchar2).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("correo_institucional", OracleDbType.Varchar2).Value = entidad.CorreoInstitucional;

                    comando.Parameters.Add("lunes", OracleDbType.Varchar2).Value = ConvertirSiNoCompleto(entidad.Lunes);
                    comando.Parameters.Add("martes", OracleDbType.Varchar2).Value = ConvertirSiNoCompleto(entidad.Martes);
                    comando.Parameters.Add("miercoles", OracleDbType.Varchar2).Value = ConvertirSiNoCompleto(entidad.Miercoles);
                    comando.Parameters.Add("jueves", OracleDbType.Varchar2).Value = ConvertirSiNoCompleto(entidad.Jueves);
                    comando.Parameters.Add("viernes", OracleDbType.Varchar2).Value = ConvertirSiNoCompleto(entidad.Viernes);
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int64).Value = entidad.IdEstudiante.Value;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<AuxiliarBeneficiados>(true, "Estudiante actualizado correctamente", entidad, null);
                    else
                        return new Response<AuxiliarBeneficiados>(false, "No se encontró el estudiante para actualizar", null, null);
                }
            }
            catch (OracleException ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error Oracle [{ex.Number}]: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarBeneficiados> Eliminar(long id)
        {
            try
            {
                if (id <= 0)
                    return new Response<AuxiliarBeneficiados>(false, "El ID debe ser mayor a cero", null, null);

                string sentencia = "DELETE FROM AUXILIAR_BENEFICIADOS WHERE id_estudiante = :id_estudiante";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int64).Value = id;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<AuxiliarBeneficiados>(true, "Estudiante eliminado correctamente", null, null);
                    else
                        return new Response<AuxiliarBeneficiados>(false, "No se encontró el estudiante con el ID especificado", null, null);
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                    return new Response<AuxiliarBeneficiados>(false, "No se puede eliminar: el estudiante está siendo utilizado", null, null);

                return new Response<AuxiliarBeneficiados>(false, $"Error Oracle [{ex.Number}]: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarBeneficiados> ObtenerPorId(long id)
        {
            try
            {
                if (id <= 0)
                    return new Response<AuxiliarBeneficiados>(false, "El ID debe ser mayor a cero", null, null);
                string sentencia = @"SELECT 
                    id_auxiliar_excel,
                    id_estudiante, 
                    numero_identificacion, 
                    tipo_identificacion, 
                    nombre, 
                    apellidos, 
                    correo_personal, 
                    correo_institucional, 
                    lunes, 
                    martes, 
                    miercoles, 
                    jueves, 
                    viernes 
                    FROM AUXILIAR_BENEFICIADOS 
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
                            AuxiliarBeneficiados estudiante = MapearAuxiliarBeneficiados(reader);
                            return new Response<AuxiliarBeneficiados>(true, "Estudiante encontrado", estudiante, null);
                        }
                        else
                        {
                            return new Response<AuxiliarBeneficiados>(false, "No se encontró el estudiante con el ID especificado", null, null);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error Oracle [{ex.Number}]: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarBeneficiados> ObtenerTodos()
        {
            try
            {
                IList<AuxiliarBeneficiados> listaEstudiantes = new List<AuxiliarBeneficiados>();

                string sentencia = @"SELECT 
                    id_auxiliar_excel,
                    id_estudiante, 
                    numero_identificacion, 
                    tipo_identificacion, 
                    nombre, 
                    apellidos, 
                    correo_personal, 
                    correo_institucional, 
                    lunes, 
                    martes, 
                    miercoles, 
                    jueves, 
                    viernes 
                    FROM AUXILIAR_BENEFICIADOS 
                    ORDER BY apellidos, nombre";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaEstudiantes.Add(MapearAuxiliarBeneficiados(reader));
                        }
                    }
                }

                if (listaEstudiantes.Count > 0)
                    return new Response<AuxiliarBeneficiados>(true, $"Se encontraron {listaEstudiantes.Count} estudiantes", null, listaEstudiantes);
                else
                    return new Response<AuxiliarBeneficiados>(true, "No hay estudiantes registrados", null, listaEstudiantes);
            }
            catch (OracleException ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error Oracle [{ex.Number}]: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarBeneficiados> BuscarPorDocumento(long documento)
        {
            try
            {
                if (documento <= 0)
                    return new Response<AuxiliarBeneficiados>(false, "El documento es requerido", null, null);

                string sentencia = @"SELECT 
                    id_auxiliar_excel,
                    id_estudiante, 
                    numero_identificacion, 
                    tipo_identificacion, 
                    nombre, 
                    apellidos, 
                    correo_personal, 
                    correo_institucional, 
                    lunes, 
                    martes, 
                    miercoles, 
                    jueves, 
                    viernes 
                    FROM AUXILIAR_BENEFICIADOS 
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
                            AuxiliarBeneficiados estudiante = MapearAuxiliarBeneficiados(reader);
                            return new Response<AuxiliarBeneficiados>(true, "Estudiante encontrado", estudiante, null);
                        }
                        else
                        {
                            return new Response<AuxiliarBeneficiados>(false, "No se encontró el estudiante con ese documento", null, null);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error Oracle [{ex.Number}]: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarBeneficiados>(false, $"Error: {ex.Message}", null, null);
            }
        }

        private AuxiliarBeneficiados MapearAuxiliarBeneficiados(OracleDataReader reader)
        {
            return new AuxiliarBeneficiados
            {
                IdAuxiliarExcel = reader["id_auxiliar_excel"] == DBNull.Value ? 0 : Convert.ToInt64(reader["id_auxiliar_excel"]),
                IdEstudiante = reader["id_estudiante"] == DBNull.Value ? (long?)null : Convert.ToInt64(reader["id_estudiante"]),
                NumeroIdentificacion = reader["numero_identificacion"] == DBNull.Value ? (long?)null : Convert.ToInt64(reader["numero_identificacion"]),
                TipoIdentificacion = reader["tipo_identificacion"]?.ToString() ?? "",
                Nombre = reader["nombre"]?.ToString() ?? "",
                Apellidos = reader["apellidos"]?.ToString() ?? "",
                CorreoPersonal = reader["correo_personal"] == DBNull.Value ? "" : reader["correo_personal"].ToString(),
                CorreoInstitucional = reader["correo_institucional"] == DBNull.Value ? "" : reader["correo_institucional"].ToString(),
                Lunes = reader["lunes"]?.ToString() ?? "NO",
                Martes = reader["martes"]?.ToString() ?? "NO",
                Miercoles = reader["miercoles"]?.ToString() ?? "NO",
                Jueves = reader["jueves"]?.ToString() ?? "NO",
                Viernes = reader["viernes"]?.ToString() ?? "NO"
            };
        }

        private string ObtenerTipoDocumentoValido(string tipoCompleto)
        {
            if (string.IsNullOrWhiteSpace(tipoCompleto))
                return "CC";

            string tipo = tipoCompleto.Trim().ToUpper();

            if (tipo.Contains("CÉDULA") || tipo.Contains("CEDULA") || tipo.Contains("CIUDADANÍA") || tipo.Contains("CIUDADANIA") || tipo == "CC")
                return "CC";
            else if (tipo.Contains("TARJETA") || tipo.Contains("IDENTIDAD") || tipo == "TI")
                return "TI";
            else if (tipo.Contains("EXTRANJERÍA") || tipo.Contains("EXTRANJERIA") || tipo == "CE")
                return "CE";
            else
                return "CC";
        }

        private string ConvertirSiNoCompleto(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return "NO";

            string v = valor.Trim().ToUpper();

            if (v == "SI" || v == "SÍ" || v == "S" || v == "YES" || v == "Y")
                return "SI";
            else
                return "NO";
        }

        private bool ExisteDocumento(long documento)
        {
            try
            {
                if (documento <= 0)
                    return false;

                string sentencia = "SELECT COUNT(*) FROM AUXILIAR_BENEFICIADOS WHERE numero_identificacion = :documento";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("documento", OracleDbType.Decimal).Value = documento;
                    conexion.Open();
                    int count = Convert.ToInt32(comando.ExecuteScalar());
                    return count > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        public Response<string> ProcesarBeneficiadosCompleto(DateTime fechaInicio, DateTime fechaFin, int limiteInasistencias)
{
    string logPath = @"C:\temp\debug_procedimiento.txt";
    OracleConnection conexion = null;
    
    try
    {
        System.IO.Directory.CreateDirectory(@"C:\temp");
        
        // Limpiar archivo anterior
        System.IO.File.WriteAllText(logPath, "=== INICIO DEBUG ===\n");
        System.IO.File.AppendAllText(logPath, $"Fecha Inicio: {fechaInicio:dd/MM/yyyy}\n");
        System.IO.File.AppendAllText(logPath, $"Fecha Fin: {fechaFin:dd/MM/yyyy}\n");
        System.IO.File.AppendAllText(logPath, $"Límite: {limiteInasistencias}\n\n");

        conexion = CrearConexion();
        System.IO.File.AppendAllText(logPath, "Conexión creada\n");
        
        conexion.Open();
        System.IO.File.AppendAllText(logPath, "Conexión abierta\n");

        using (OracleCommand comando = new OracleCommand("SP_PROCESAR_BENEFICIADOS_COMPLETO", conexion))
        {
            comando.CommandType = CommandType.StoredProcedure;
            comando.CommandTimeout = 300;

            comando.Parameters.Add("p_fecha_inicio", OracleDbType.Date).Value = fechaInicio;
            comando.Parameters.Add("p_fecha_fin", OracleDbType.Date).Value = fechaFin;
            comando.Parameters.Add("p_limite_inasistencias", OracleDbType.Int32).Value = limiteInasistencias;


            OracleParameter paramResultado = new OracleParameter("p_resultado", OracleDbType.Varchar2, 4000);
            paramResultado.Direction = ParameterDirection.Output;
            comando.Parameters.Add(paramResultado);

            System.IO.File.AppendAllText(logPath, "Ejecutando procedimiento...\n");
            comando.ExecuteNonQuery();
            System.IO.File.AppendAllText(logPath, "Procedimiento ejecutado\n");

            string resultado = paramResultado.Value?.ToString() ?? "";

            System.IO.File.AppendAllText(logPath, $"\n=== RESULTADO ===\n");
            System.IO.File.AppendAllText(logPath, $"[{resultado}]\n");
            System.IO.File.AppendAllText(logPath, $"Longitud: {resultado.Length}\n\n");

            if (string.IsNullOrWhiteSpace(resultado))
            {
                System.IO.File.AppendAllText(logPath, "ERROR: Resultado vacío\n");
                return new Response<string>(false, "El procedimiento no devolvió ningún resultado", null, null);
            }

            if (resultado.StartsWith("EXITOSO"))
            {
                System.IO.File.AppendAllText(logPath, "Resultado empieza con EXITOSO\n");
                
                string[] partes = resultado.Split('|');
                
                System.IO.File.AppendAllText(logPath, $"\n=== PARTES ({partes.Length} total) ===\n");
                for (int i = 0; i < partes.Length; i++)
                {
                    System.IO.File.AppendAllText(logPath, $"Parte[{i}]: [{partes[i]}]\n");
                }

                if (partes.Length < 7)
                {
                    System.IO.File.AppendAllText(logPath, $"\nERROR: Se esperaban 7 partes, solo hay {partes.Length}\n");
                    return new Response<string>(false, $"Formato inválido. Se esperaban 7 partes, se recibieron {partes.Length}", null, null);
                }

                string mensaje = $"Proceso completado exitosamente:\n\n" +
                               $"ESTUDIANTES:\n" +
                               $"Nuevos: {partes[1]}\n" +
                               $"Reactivados (ACTIVO): {partes[2]}\n" +
                               $"Inactivados: {partes[3]}\n\n" +
                               $"RESERVAS:\n" +
                               $"Creadas: {partes[4]}\n" +
                               $"Canceladas: {partes[5]}\n\n" +
                               $"Días del semestre: {partes[6]}\n" +
                               $"Límite configurado: {limiteInasistencias} inasistencias";

                System.IO.File.AppendAllText(logPath, "\n=== ÉXITO - Mensaje formateado correctamente ===\n");
                return new Response<string>(true, mensaje, resultado, null);
            }
            else if (resultado.StartsWith("ERROR"))
            {
                System.IO.File.AppendAllText(logPath, $"ERROR devuelto por procedimiento: {resultado}\n");
                return new Response<string>(false, $"Error reportado: {resultado}", null, null);
            }
            else
            {
                System.IO.File.AppendAllText(logPath, $"Respuesta inesperada: {resultado}\n");
                return new Response<string>(false, $"Respuesta inesperada: {resultado}", null, null);
            }
        }
    }
    catch (OracleException oex)
    {
        string errorMsg = $"Error Oracle [{oex.Number}]: {oex.Message}\n\nStackTrace: {oex.StackTrace}";
        System.IO.File.AppendAllText(logPath, $"\n=== EXCEPCIÓN ORACLE ===\n{errorMsg}\n");
        return new Response<string>(false, errorMsg, null, null);
    }
    catch (Exception ex)
    {
        string errorMsg = $"Error: {ex.Message}\n\nTipo: {ex.GetType().Name}\n\nStackTrace: {ex.StackTrace}";
        System.IO.File.AppendAllText(logPath, $"\n=== EXCEPCIÓN GENERAL ===\n{errorMsg}\n");
        return new Response<string>(false, errorMsg, null, null);
    }
    finally
    {
        if (conexion != null && conexion.State == ConnectionState.Open)
        {
            conexion.Close();
            System.IO.File.AppendAllText(logPath, "Conexión cerrada\n");
        }
    }
}

        private OracleConnection CrearConexion()
        {
            return Conection.GetInstancia().CrearConexion();
        }

        public async Task<Response<AuxiliarBeneficiados>> InsertarAsync(AuxiliarBeneficiados entidad)
        {
            return await Task.Run(() => Insertar(entidad));
        }

        public async Task<Response<AuxiliarBeneficiados>> ObtenerTodosAsync()
        {
            return await Task.Run(() => ObtenerTodos());
        }
    }
}