using ENTITY;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL
{
    public class AuxiliarCarreraRepository
    {
        public Response<AuxiliarCarrera> Insertar(AuxiliarCarrera entidad)
        {
            try
            {
                if (entidad == null)
                    return new Response<AuxiliarCarrera>(false, "Los datos son requeridos", null, null);

                if (!entidad.Documento.HasValue || entidad.Documento.Value <= 0)
                    return new Response<AuxiliarCarrera>(false, "El documento es requerido", null, null);

                if (string.IsNullOrWhiteSpace(entidad.Programa))
                    return new Response<AuxiliarCarrera>(false, "El programa es requerido", null, null);

                if (ExisteRegistro(entidad.Documento.Value, entidad.Programa))
                    return new Response<AuxiliarCarrera>(false, $"Ya existe un registro para el documento {entidad.Documento.Value} y programa {entidad.Programa}", null, null);

                string sentencia = @"INSERT INTO AUXILIAR_CARRERA 
                    (documento, programa, correo_institucional, 
                     lunes, martes, miercoles, jueves, viernes)
                    VALUES 
                    (:documento, :programa, :correo_institucional, 
                     :lunes, :martes, :miercoles, :jueves, :viernes)";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    string lunes = ConvertirSiNoCompleto(entidad.Lunes);
                    string martes = ConvertirSiNoCompleto(entidad.Martes);
                    string miercoles = ConvertirSiNoCompleto(entidad.Miercoles);
                    string jueves = ConvertirSiNoCompleto(entidad.Jueves);
                    string viernes = ConvertirSiNoCompleto(entidad.Viernes);

                    comando.Parameters.Add("documento", OracleDbType.Decimal).Value = entidad.Documento.Value;
                    comando.Parameters.Add("programa", OracleDbType.Varchar2, 200).Value = entidad.Programa;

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
                        return new Response<AuxiliarCarrera>(true, "Registro insertado correctamente", entidad, null);
                    else
                        return new Response<AuxiliarCarrera>(false, "No se pudo insertar el registro", null, null);
                }
            }
            catch (OracleException ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error Oracle [{ex.Number}]: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarCarrera> Actualizar(AuxiliarCarrera entidad)
        {
            try
            {
                if (entidad == null || entidad.IdAuxiliarCarrera <= 0)
                    return new Response<AuxiliarCarrera>(false, "Datos inválidos para actualizar", null, null);

                if (string.IsNullOrWhiteSpace(entidad.Programa))
                    return new Response<AuxiliarCarrera>(false, "El programa es requerido", null, null);

                string sentencia = @"UPDATE AUXILIAR_CARRERA SET 
                    programa = :programa, 
                    correo_institucional = :correo_institucional,
                    lunes = :lunes,
                    martes = :martes,
                    miercoles = :miercoles,
                    jueves = :jueves,
                    viernes = :viernes
                    WHERE id_auxiliar_carrera = :id_auxiliar_carrera";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("programa", OracleDbType.Varchar2).Value = entidad.Programa;

                    if (string.IsNullOrWhiteSpace(entidad.CorreoInstitucional))
                        comando.Parameters.Add("correo_institucional", OracleDbType.Varchar2).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("correo_institucional", OracleDbType.Varchar2).Value = entidad.CorreoInstitucional;

                    comando.Parameters.Add("lunes", OracleDbType.Varchar2).Value = ConvertirSiNoCompleto(entidad.Lunes);
                    comando.Parameters.Add("martes", OracleDbType.Varchar2).Value = ConvertirSiNoCompleto(entidad.Martes);
                    comando.Parameters.Add("miercoles", OracleDbType.Varchar2).Value = ConvertirSiNoCompleto(entidad.Miercoles);
                    comando.Parameters.Add("jueves", OracleDbType.Varchar2).Value = ConvertirSiNoCompleto(entidad.Jueves);
                    comando.Parameters.Add("viernes", OracleDbType.Varchar2).Value = ConvertirSiNoCompleto(entidad.Viernes);
                    comando.Parameters.Add("id_auxiliar_carrera", OracleDbType.Int64).Value = entidad.IdAuxiliarCarrera;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<AuxiliarCarrera>(true, "Registro actualizado correctamente", entidad, null);
                    else
                        return new Response<AuxiliarCarrera>(false, "No se encontró el registro para actualizar", null, null);
                }
            }
            catch (OracleException ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error Oracle [{ex.Number}]: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarCarrera> Eliminar(long id)
        {
            try
            {
                if (id <= 0)
                    return new Response<AuxiliarCarrera>(false, "El ID debe ser mayor a cero", null, null);

                string sentencia = "DELETE FROM AUXILIAR_CARRERA WHERE id_auxiliar_carrera = :id_auxiliar_carrera";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_auxiliar_carrera", OracleDbType.Int64).Value = id;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<AuxiliarCarrera>(true, "Registro eliminado correctamente", null, null);
                    else
                        return new Response<AuxiliarCarrera>(false, "No se encontró el registro con el ID especificado", null, null);
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                    return new Response<AuxiliarCarrera>(false, "No se puede eliminar: el registro está siendo utilizado", null, null);

                return new Response<AuxiliarCarrera>(false, $"Error Oracle [{ex.Number}]: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarCarrera> ObtenerPorId(long id)
        {
            try
            {
                if (id <= 0)
                    return new Response<AuxiliarCarrera>(false, "El ID debe ser mayor a cero", null, null);

                string sentencia = @"SELECT 
                    id_auxiliar_carrera, 
                    documento, 
                    programa, 
                    correo_institucional, 
                    lunes, 
                    martes, 
                    miercoles, 
                    jueves, 
                    viernes 
                    FROM AUXILIAR_CARRERA 
                    WHERE id_auxiliar_carrera = :id_auxiliar_carrera";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_auxiliar_carrera", OracleDbType.Int64).Value = id;

                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            AuxiliarCarrera registro = MapearAuxiliarCarrera(reader);
                            return new Response<AuxiliarCarrera>(true, "Registro encontrado", registro, null);
                        }
                        else
                        {
                            return new Response<AuxiliarCarrera>(false, "No se encontró el registro con el ID especificado", null, null);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error Oracle [{ex.Number}]: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarCarrera> ObtenerTodos()
        {
            try
            {
                IList<AuxiliarCarrera> listaRegistros = new List<AuxiliarCarrera>();

                string sentencia = @"SELECT 
                    id_auxiliar_carrera, 
                    documento, 
                    programa, 
                    correo_institucional, 
                    lunes, 
                    martes, 
                    miercoles, 
                    jueves, 
                    viernes 
                    FROM AUXILIAR_CARRERA 
                    ORDER BY documento, programa";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaRegistros.Add(MapearAuxiliarCarrera(reader));
                        }
                    }
                }

                if (listaRegistros.Count > 0)
                    return new Response<AuxiliarCarrera>(true, $"Se encontraron {listaRegistros.Count} registros", null, listaRegistros);
                else
                    return new Response<AuxiliarCarrera>(true, "No hay registros", null, listaRegistros);
            }
            catch (OracleException ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error Oracle [{ex.Number}]: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarCarrera> BuscarPorDocumento(long documento)
        {
            try
            {
                if (documento <= 0)
                    return new Response<AuxiliarCarrera>(false, "El documento es requerido", null, null);

                IList<AuxiliarCarrera> listaRegistros = new List<AuxiliarCarrera>();

                string sentencia = @"SELECT 
                    id_auxiliar_carrera, 
                    documento, 
                    programa, 
                    correo_institucional, 
                    lunes, 
                    martes, 
                    miercoles, 
                    jueves, 
                    viernes 
                    FROM AUXILIAR_CARRERA 
                    WHERE documento = :documento
                    ORDER BY programa";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("documento", OracleDbType.Decimal).Value = documento;

                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaRegistros.Add(MapearAuxiliarCarrera(reader));
                        }
                    }
                }

                if (listaRegistros.Count > 0)
                    return new Response<AuxiliarCarrera>(true, $"Se encontraron {listaRegistros.Count} registros", null, listaRegistros);
                else
                    return new Response<AuxiliarCarrera>(false, "No se encontraron registros con ese documento", null, null);
            }
            catch (OracleException ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error Oracle [{ex.Number}]: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<AuxiliarCarrera> BuscarPorPrograma(string programa)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(programa))
                    return new Response<AuxiliarCarrera>(false, "El programa es requerido", null, null);

                IList<AuxiliarCarrera> listaRegistros = new List<AuxiliarCarrera>();

                string sentencia = @"SELECT 
                    id_auxiliar_carrera, 
                    documento, 
                    programa, 
                    correo_institucional, 
                    lunes, 
                    martes, 
                    miercoles, 
                    jueves, 
                    viernes 
                    FROM AUXILIAR_CARRERA 
                    WHERE UPPER(programa) LIKE '%' || UPPER(:programa) || '%'
                    ORDER BY documento";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("programa", OracleDbType.Varchar2).Value = programa;

                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaRegistros.Add(MapearAuxiliarCarrera(reader));
                        }
                    }
                }

                if (listaRegistros.Count > 0)
                    return new Response<AuxiliarCarrera>(true, $"Se encontraron {listaRegistros.Count} registros", null, listaRegistros);
                else
                    return new Response<AuxiliarCarrera>(false, "No se encontraron registros con ese programa", null, null);
            }
            catch (OracleException ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error Oracle [{ex.Number}]: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<AuxiliarCarrera>(false, $"Error: {ex.Message}", null, null);
            }
        }


        private AuxiliarCarrera MapearAuxiliarCarrera(OracleDataReader reader)
        {
            return new AuxiliarCarrera
            {
                IdAuxiliarCarrera = Convert.ToInt64(reader["id_auxiliar_carrera"]),
                Documento = reader["documento"] == DBNull.Value ? (long?)null : Convert.ToInt64(reader["documento"]),
                Programa = reader["programa"]?.ToString() ?? "",
                CorreoInstitucional = reader["correo_institucional"] == DBNull.Value ? "" : reader["correo_institucional"].ToString(),
                Lunes = reader["lunes"]?.ToString() ?? "NO",
                Martes = reader["martes"]?.ToString() ?? "NO",
                Miercoles = reader["miercoles"]?.ToString() ?? "NO",
                Jueves = reader["jueves"]?.ToString() ?? "NO",
                Viernes = reader["viernes"]?.ToString() ?? "NO"
            };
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

        private bool ExisteRegistro(long documento, string programa)
        {
            try
            {
                if (documento <= 0 || string.IsNullOrWhiteSpace(programa))
                    return false;

                string sentencia = @"SELECT COUNT(*) FROM AUXILIAR_CARRERA 
                                   WHERE documento = :documento 
                                   AND UPPER(programa) = UPPER(:programa)";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("documento", OracleDbType.Decimal).Value = documento;
                    comando.Parameters.Add("programa", OracleDbType.Varchar2).Value = programa;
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

        private OracleConnection CrearConexion()
        {
            return Conection.GetInstancia().CrearConexion();
        }

        public async Task<Response<AuxiliarCarrera>> InsertarAsync(AuxiliarCarrera entidad)
        {
            return await Task.Run(() => Insertar(entidad));
        }

        public async Task<Response<AuxiliarCarrera>> ActualizarAsync(AuxiliarCarrera entidad)
        {
            return await Task.Run(() => Actualizar(entidad));
        }

        public async Task<Response<AuxiliarCarrera>> EliminarAsync(long id)
        {
            return await Task.Run(() => Eliminar(id));
        }

        public async Task<Response<AuxiliarCarrera>> ObtenerPorIdAsync(long id)
        {
            return await Task.Run(() => ObtenerPorId(id));
        }

        public async Task<Response<AuxiliarCarrera>> ObtenerTodosAsync()
        {
            return await Task.Run(() => ObtenerTodos());
        }

        public async Task<Response<AuxiliarCarrera>> BuscarPorDocumentoAsync(long documento)
        {
            return await Task.Run(() => BuscarPorDocumento(documento));
        }

        public async Task<Response<AuxiliarCarrera>> BuscarPorProgramaAsync(string programa)
        {
            return await Task.Run(() => BuscarPorPrograma(programa));
        }
    }
}