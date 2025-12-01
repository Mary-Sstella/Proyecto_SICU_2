using System;
using System.Collections.Generic;
using Oracle.ManagedDataAccess.Client;
using ENTITY;

namespace DAL
{

    public class ComprobanteRepository : BaseRepository, IRepository<Comprobante>
    {
        public Response<Comprobante> Insertar(Comprobante entidad)
        {
            try
            {
                var validacion = ValidarComprobanteParaInsertar(entidad);
                if (!validacion.Exito)
                    return validacion;

                string sentencia = @"INSERT INTO COMPROBANTES (
                        ID_CARTERA, ID_ESTUDIANTE, NUMERO_IDENTIFICACION, NOMBRE_ARCHIVO,
                        URL_COMPROBANTE, TIPO_ARCHIVO, TAMANO_ARCHIVO, CHECKSUM_MD5,
                        FECHA_SUBIDA, VALIDACION_AUTOMATICA
                    ) VALUES (
                        :id_cartera, :id_estudiante, :numero_identificacion, :nombre_archivo,
                        :url_comprobante, :tipo_archivo, :tamano_archivo, :checksum_md5,
                        CURRENT_TIMESTAMP, :validacion_automatica
                    )";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_cartera", OracleDbType.Int32).Value = entidad.IdCartera;
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int32).Value = entidad.IdEstudiante;
                    comando.Parameters.Add("numero_identificacion", OracleDbType.Int64).Value = entidad.NumeroIdentificacion;

                    AgregarParametroOpcional(comando, "nombre_archivo", entidad.NombreArchivo);
                    AgregarParametroClob(comando, "url_comprobante", entidad.UrlComprobante);
                    AgregarParametroOpcional(comando, "tipo_archivo", entidad.TipoArchivo);

                    comando.Parameters.Add("tamano_archivo", OracleDbType.Int32).Value = entidad.TamanoArchivo;

                    AgregarParametroOpcional(comando, "checksum_md5", entidad.ChecksumMD5);
                    comando.Parameters.Add("validacion_automatica", OracleDbType.Char).Value = entidad.ValidacionAutomatica;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<Comprobante>(true, "Comprobante insertado exitosamente", entidad, null);
                    else
                        return new Response<Comprobante>(false, "No se pudo insertar el comprobante", null, null);
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1) 
                    return new Response<Comprobante>(false, "Ya existe un comprobante con estos datos", null, null);

                return new Response<Comprobante>(false, $"Error Oracle: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Comprobante>(false, $"Error al insertar comprobante: {ex.Message}", null, null);
            }
        }
        public Response<Comprobante> Actualizar(Comprobante entidad)
        {
            try
            {
                var validacion = ValidarComprobanteParaActualizar(entidad);
                if (!validacion.Exito)
                    return validacion;

                string sentencia = @"UPDATE COMPROBANTES SET
                        VALIDACION_AUTOMATICA = :validacion,
                        SCORE_VALIDACION = :score,
                        OBSERVACIONES_VALIDACION = :observaciones
                    WHERE ID_COMPROBANTE = :id";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("validacion", OracleDbType.Char).Value = entidad.ValidacionAutomatica;

                    AgregarParametroNumericoOpcional(comando, "score", entidad.ScoreValidacion);
                    AgregarParametroOpcional(comando, "observaciones", entidad.ObservacionesValidacion);

                    comando.Parameters.Add("id", OracleDbType.Int32).Value = entidad.IdComprobante;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<Comprobante>(true, "Comprobante actualizado", entidad, null);
                    else
                        return new Response<Comprobante>(false, "No se encontró el comprobante para actualizar", null, null);
                }
            }
            catch (OracleException ex)
            {
                return new Response<Comprobante>(false, $"Error Oracle: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Comprobante>(false, $"Error al actualizar: {ex.Message}", null, null);
            }
        }


        public Response<Comprobante> Eliminar(int id)
        {
            try
            {
                if (id <= 0)
                    return new Response<Comprobante>(false, "El ID debe ser mayor a cero", null, null);

                string sentencia = "DELETE FROM COMPROBANTES WHERE ID_COMPROBANTE = :id";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id", OracleDbType.Int32).Value = id;
                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<Comprobante>(true, "Comprobante eliminado", null, null);
                    else
                        return new Response<Comprobante>(false, "No se encontró el comprobante con el ID especificado", null, null);
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292) 
                    return new Response<Comprobante>(false, "No se puede eliminar: el comprobante está siendo utilizado", null, null);

                return new Response<Comprobante>(false, $"Error Oracle: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Comprobante>(false, $"Error al eliminar: {ex.Message}", null, null);
            }
        }

        public Response<Comprobante> ObtenerPorId(int id)
        {
            try
            {
                if (id <= 0)
                    return new Response<Comprobante>(false, "El ID debe ser mayor a cero", null, null);

                string sentencia = @"SELECT 
                        ID_COMPROBANTE, ID_CARTERA, ID_ESTUDIANTE, NUMERO_IDENTIFICACION,
                        NOMBRE_ARCHIVO, URL_COMPROBANTE, TIPO_ARCHIVO, TAMANO_ARCHIVO,
                        CHECKSUM_MD5, FECHA_SUBIDA, VALIDACION_AUTOMATICA,
                        SCORE_VALIDACION, OBSERVACIONES_VALIDACION, ARCHIVO_ID_DRIVE
                    FROM COMPROBANTES 
                    WHERE ID_COMPROBANTE = :id";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id", OracleDbType.Int32).Value = id;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var comprobante = MapearComprobante(reader);
                            return new Response<Comprobante>(true, "Comprobante encontrado", comprobante, null);
                        }
                        else
                        {
                            return new Response<Comprobante>(false, "Comprobante no encontrado", null, null);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<Comprobante>(false, $"Error Oracle: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Comprobante>(false, $"Error: {ex.Message}", null, null);
            }
        }
        public Response<Comprobante> ObtenerTodos()
        {
            try
            {
                string sentencia = @"SELECT 
                        ID_COMPROBANTE, ID_CARTERA, ID_ESTUDIANTE, NUMERO_IDENTIFICACION,
                        NOMBRE_ARCHIVO, URL_COMPROBANTE, TIPO_ARCHIVO, TAMANO_ARCHIVO,
                        CHECKSUM_MD5, FECHA_SUBIDA, VALIDACION_AUTOMATICA,
                        SCORE_VALIDACION, OBSERVACIONES_VALIDACION, ARCHIVO_ID_DRIVE
                    FROM COMPROBANTES 
                    ORDER BY FECHA_SUBIDA DESC";

                List<Comprobante> lista = new List<Comprobante>();

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    conexion.Open();
                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(MapearComprobante(reader));
                        }
                    }
                }

                if (lista.Count > 0)
                    return new Response<Comprobante>(true, $"Se encontraron {lista.Count} comprobantes", null, lista);
                else
                    return new Response<Comprobante>(true, "No hay comprobantes registrados", null, lista);
            }
            catch (OracleException ex)
            {
                return new Response<Comprobante>(false, $"Error Oracle: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Comprobante>(false, $"Error: {ex.Message}", null, null);
            }
        }
        public Response<Comprobante> ObtenerPorIdCartera(int idCartera)
        {
            try
            {
                if (idCartera <= 0)
                    return new Response<Comprobante>(false, "El ID de cartera debe ser mayor a cero", null, null);

                string sentencia = @"SELECT 
                        ID_COMPROBANTE, ID_CARTERA, ID_ESTUDIANTE, NUMERO_IDENTIFICACION,
                        NOMBRE_ARCHIVO, URL_COMPROBANTE, TIPO_ARCHIVO, TAMANO_ARCHIVO,
                        CHECKSUM_MD5, FECHA_SUBIDA, VALIDACION_AUTOMATICA,
                        SCORE_VALIDACION, OBSERVACIONES_VALIDACION, ARCHIVO_ID_DRIVE
                    FROM COMPROBANTES
                    WHERE ID_CARTERA = :id_cartera
                    ORDER BY FECHA_SUBIDA DESC
                    FETCH FIRST 1 ROW ONLY";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_cartera", OracleDbType.Int32).Value = idCartera;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var comprobante = MapearComprobante(reader);
                            return new Response<Comprobante>(true, "Comprobante encontrado", comprobante, null);
                        }
                        else
                        {
                            return new Response<Comprobante>(false, "No se encontró comprobante para esta cartera", null, null);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<Comprobante>(false, $"Error Oracle: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Comprobante>(false, $"Error al obtener comprobante: {ex.Message}", null, null);
            }
        }
        private Comprobante MapearComprobante(OracleDataReader reader)
        {
            return new Comprobante
            {
                IdComprobante = Convert.ToInt32(reader["ID_COMPROBANTE"]),
                IdCartera = Convert.ToInt32(reader["ID_CARTERA"]),
                IdEstudiante = LeerCampoNumericoInt(reader, "ID_ESTUDIANTE"),
                NumeroIdentificacion = LeerCampoNumericoLong(reader, "NUMERO_IDENTIFICACION"),
                NombreArchivo = LeerCampoOpcional(reader, "NOMBRE_ARCHIVO"),
                UrlComprobante = ObtenerUrlComprobante(reader),
                TipoArchivo = LeerCampoOpcional(reader, "TIPO_ARCHIVO"),
                TamanoArchivo = LeerCampoNumericoInt(reader, "TAMANO_ARCHIVO"),
                ChecksumMD5 = LeerCampoOpcional(reader, "CHECKSUM_MD5"),
                FechaSubida = LeerCampoFecha(reader, "FECHA_SUBIDA"),
                ValidacionAutomatica = LeerCampoChar(reader, "VALIDACION_AUTOMATICA"),
                ScoreValidacion = LeerCampoNumericoOpcionalInt(reader, "SCORE_VALIDACION"),
                ObservacionesValidacion = LeerCampoOpcional(reader, "OBSERVACIONES_VALIDACION")
            };
        }
        private string ObtenerUrlComprobante(OracleDataReader reader)
        {
            // Primero intenta leer URL_COMPROBANTE
            if (reader["URL_COMPROBANTE"] != DBNull.Value &&
                !string.IsNullOrWhiteSpace(reader["URL_COMPROBANTE"].ToString()))
            {
                return reader["URL_COMPROBANTE"].ToString();
            }
            if (TieneColumna(reader, "ARCHIVO_ID_DRIVE") &&
                reader["ARCHIVO_ID_DRIVE"] != DBNull.Value &&
                !string.IsNullOrWhiteSpace(reader["ARCHIVO_ID_DRIVE"].ToString()))
            {
                return $"https://drive.google.com/file/d/{reader["ARCHIVO_ID_DRIVE"]}/view";
            }

            return null;
        }

        private bool TieneColumna(OracleDataReader reader, string nombreColumna)
        {
            try
            {
                return reader.GetOrdinal(nombreColumna) >= 0;
            }
            catch
            {
                return false;
            }
        }

        private string LeerCampoOpcional(OracleDataReader reader, string nombreCampo)
        {
            return reader[nombreCampo] == DBNull.Value ? null : reader[nombreCampo].ToString();
        }

        private int LeerCampoNumericoInt(OracleDataReader reader, string nombreCampo)
        {
            return reader[nombreCampo] == DBNull.Value ? 0 : Convert.ToInt32(reader[nombreCampo]);
        }

        private long LeerCampoNumericoLong(OracleDataReader reader, string nombreCampo)
        {
            return reader[nombreCampo] == DBNull.Value ? 0 : Convert.ToInt64(reader[nombreCampo]);
        }

        private int? LeerCampoNumericoOpcionalInt(OracleDataReader reader, string nombreCampo)
        {
            return reader[nombreCampo] == DBNull.Value ? (int?)null : Convert.ToInt32(reader[nombreCampo]);
        }


        private DateTime LeerCampoFecha(OracleDataReader reader, string nombreCampo)
        {
            return reader[nombreCampo] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader[nombreCampo]);
        }

        private char LeerCampoChar(OracleDataReader reader, string nombreCampo)
        {
            return reader[nombreCampo] == DBNull.Value ? '0' : Convert.ToChar(reader[nombreCampo]);
        }

        private void AgregarParametroOpcional(OracleCommand comando, string nombreParametro, string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                comando.Parameters.Add(nombreParametro, OracleDbType.Varchar2).Value = DBNull.Value;
            else
                comando.Parameters.Add(nombreParametro, OracleDbType.Varchar2).Value = valor;
        }
        private void AgregarParametroClob(OracleCommand comando, string nombreParametro, string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                comando.Parameters.Add(nombreParametro, OracleDbType.Clob).Value = DBNull.Value;
            else
                comando.Parameters.Add(nombreParametro, OracleDbType.Clob).Value = valor;
        }

        private void AgregarParametroNumericoOpcional(OracleCommand comando, string nombreParametro, int? valor)
        {
            if (valor.HasValue)
                comando.Parameters.Add(nombreParametro, OracleDbType.Int32).Value = valor.Value;
            else
                comando.Parameters.Add(nombreParametro, OracleDbType.Int32).Value = DBNull.Value;
        }

        private Response<Comprobante> ValidarComprobanteParaInsertar(Comprobante entidad)
        {
            if (entidad == null)
                return new Response<Comprobante>(false, "Los datos del comprobante son requeridos", null, null);

            if (entidad.IdCartera <= 0)
                return new Response<Comprobante>(false, "El ID de cartera es requerido y debe ser mayor a cero", null, null);

            if (entidad.IdEstudiante <= 0)
                return new Response<Comprobante>(false, "El ID de estudiante es requerido y debe ser mayor a cero", null, null);

            if (entidad.NumeroIdentificacion <= 0)
                return new Response<Comprobante>(false, "El número de identificación es requerido y debe ser mayor a cero", null, null);

            return new Response<Comprobante>(true, "", null, null);
        }

        private Response<Comprobante> ValidarComprobanteParaActualizar(Comprobante entidad)
        {
            if (entidad == null || entidad.IdComprobante <= 0)
                return new Response<Comprobante>(false, "Datos inválidos para actualizar", null, null);

            return new Response<Comprobante>(true, "", null, null);
        }
    }
}