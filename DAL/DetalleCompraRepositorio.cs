using ENTITY;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;

namespace DAL
{
    public class DetalleCompraRepository : BaseRepository, IRepository<DetalleCompra>
    {

        public Response<DetalleCompra> Insertar(DetalleCompra entidad)
        {
            try
            {
                var validacion = ValidarDetalleCompraParaInsertar(entidad);
                if (!validacion.Exito)
                    return validacion;

                string sentencia = @"INSERT INTO CARTERA 
                    (id_cartera, id_estudiante, fecha_factura, estado)
                    VALUES 
                    (cartera_seq.NEXTVAL, :id_estudiante, :fecha_factura, :estado)
                    RETURNING id_cartera INTO :id_cartera_out";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int64).Value = entidad.IdEstudiante.Value;
                    if (entidad.FechaFactura.HasValue)
                        comando.Parameters.Add("fecha_factura", OracleDbType.Date).Value = entidad.FechaFactura.Value;
                    else
                        comando.Parameters.Add("fecha_factura", OracleDbType.Date).Value = DateTime.Now;
                    string estado = string.IsNullOrWhiteSpace(entidad.Estado) ? "PENDIENTE" : entidad.Estado.ToUpper();
                    comando.Parameters.Add("estado", OracleDbType.Varchar2, 20).Value = estado;

                    OracleParameter paramId = new OracleParameter("id_cartera_out", OracleDbType.Int64);
                    paramId.Direction = ParameterDirection.Output;
                    comando.Parameters.Add(paramId);

                    conexion.Open();
                    comando.ExecuteNonQuery();

                    long nuevoId = Convert.ToInt64(paramId.Value.ToString());
                    entidad.IdCartera = nuevoId;

                    return new Response<DetalleCompra>(true, "Cartera registrada correctamente", entidad, null);
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1) 
                    return new Response<DetalleCompra>(false, "Ya existe un registro con estos datos", null, null);

                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al registrar la cartera: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> Actualizar(DetalleCompra entidad)
        {
            try
            {
                var validacion = ValidarDetalleCompraParaActualizar(entidad);
                if (!validacion.Exito)
                    return validacion;

                string sentencia = @"UPDATE CARTERA SET 
                            fecha_factura = :fecha_factura,
                            estado = :estado
                            WHERE id_cartera = :id_cartera";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    AgregarParametroFechaOpcional(comando, "fecha_factura", entidad.FechaFactura);

                    string estado = string.IsNullOrWhiteSpace(entidad.Estado) ? "PENDIENTE" : entidad.Estado.ToUpper();
                    comando.Parameters.Add("estado", OracleDbType.Varchar2).Value = estado;
                    comando.Parameters.Add("id_cartera", OracleDbType.Int64).Value = entidad.IdCartera;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<DetalleCompra>(true, "Cartera actualizada correctamente", entidad, null);
                    else
                        return new Response<DetalleCompra>(false, "No se encontró el registro para actualizar", null, null);
                }
            }
            catch (OracleException ex)
            {
                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al actualizar la cartera: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> Eliminar(int id)
        {
            try
            {
                if (id <= 0)
                    return new Response<DetalleCompra>(false, "El ID debe ser mayor a cero", null, null);

                string sentencia = "DELETE FROM CARTERA WHERE id_cartera = :id_cartera";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_cartera", OracleDbType.Int64).Value = id;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<DetalleCompra>(true, "Registro eliminado correctamente", null, null);
                    else
                        return new Response<DetalleCompra>(false, "No se encontró el registro con el ID especificado", null, null);
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292) 
                    return new Response<DetalleCompra>(false, "No se puede eliminar: el registro está siendo utilizado", null, null);

                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al eliminar: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPorId(int id)
        {
            try
            {
                if (id <= 0)
                    return new Response<DetalleCompra>(false, "El ID debe ser mayor a cero", null, null);

                string sentencia = @"SELECT 
                    c.id_cartera, 
                    c.id_estudiante, 
                    c.fecha_factura, 
                    c.estado,
                    e.numero_identificacion,
                    e.nombres || ' ' || e.apellidos as nombre_completo,
                    comp.fecha_subida as fecha_comprobante
                    FROM CARTERA c
                    LEFT JOIN ESTUDIANTE e ON c.id_estudiante = e.id_estudiante
                    LEFT JOIN COMPROBANTES comp ON c.id_cartera = comp.id_cartera
                    WHERE c.id_cartera = :id_cartera";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_cartera", OracleDbType.Int64).Value = id;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            DetalleCompra cartera = MapearDetalleCompraCompleto(reader);
                            return new Response<DetalleCompra>(true, "Registro encontrado", cartera, null);
                        }
                        else
                        {
                            return new Response<DetalleCompra>(false, "No se encontró el registro con el ID especificado", null, null);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener el registro: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerTodos()
        {
            try
            {
                IList<DetalleCompra> listaCarteras = new List<DetalleCompra>();

                string sentencia = @"SELECT 
                    c.id_cartera, 
                    c.id_estudiante, 
                    c.fecha_factura, 
                    c.estado,
                    e.numero_identificacion,
                    e.nombres || ' ' || e.apellidos as nombre_completo,
                    comp.fecha_subida as fecha_comprobante
                    FROM CARTERA c
                    LEFT JOIN ESTUDIANTE e ON c.id_estudiante = e.id_estudiante
                    LEFT JOIN COMPROBANTES comp ON c.id_cartera = comp.id_cartera
                    ORDER BY c.fecha_factura DESC, c.id_cartera DESC";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaCarteras.Add(MapearDetalleCompraCompleto(reader));
                        }
                    }
                }

                if (listaCarteras.Count > 0)
                    return new Response<DetalleCompra>(true, $"Se encontraron {listaCarteras.Count} registros", null, listaCarteras);
                else
                    return new Response<DetalleCompra>(true, "No hay registros", null, listaCarteras);
            }
            catch (OracleException ex)
            {
                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener los registros: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPorEstudiante(long idEstudiante)
        {
            try
            {
                if (idEstudiante <= 0)
                    return new Response<DetalleCompra>(false, "El ID del estudiante debe ser mayor a cero", null, null);

                IList<DetalleCompra> listaCarteras = new List<DetalleCompra>();

                string sentencia = @"SELECT 
                    c.id_cartera, 
                    c.id_estudiante, 
                    c.fecha_factura, 
                    c.estado,
                    e.numero_identificacion,
                    e.nombres || ' ' || e.apellidos as nombre_completo,
                    comp.fecha_subida as fecha_comprobante
                    FROM CARTERA c
                    LEFT JOIN ESTUDIANTE e ON c.id_estudiante = e.id_estudiante
                    LEFT JOIN COMPROBANTES comp ON c.id_cartera = comp.id_cartera
                    WHERE c.id_estudiante = :id_estudiante
                    ORDER BY c.fecha_factura DESC";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int64).Value = idEstudiante;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaCarteras.Add(MapearDetalleCompraCompleto(reader));
                        }
                    }
                }

                if (listaCarteras.Count > 0)
                    return new Response<DetalleCompra>(true, $"Se encontraron {listaCarteras.Count} registros del estudiante", null, listaCarteras);
                else
                    return new Response<DetalleCompra>(true, "El estudiante no tiene registros", null, listaCarteras);
            }
            catch (OracleException ex)
            {
                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener los registros: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPorEstado(string estado)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(estado))
                    return new Response<DetalleCompra>(false, "El estado es requerido", null, null);

                IList<DetalleCompra> listaCarteras = new List<DetalleCompra>();

                string sentencia = @"SELECT 
                    c.id_cartera, 
                    c.id_estudiante, 
                    c.fecha_factura, 
                    c.estado,
                    e.numero_identificacion,
                    e.nombres || ' ' || e.apellidos as nombre_completo,
                    comp.fecha_subida as fecha_comprobante
                    FROM CARTERA c
                    LEFT JOIN ESTUDIANTE e ON c.id_estudiante = e.id_estudiante
                    LEFT JOIN COMPROBANTES comp ON c.id_cartera = comp.id_cartera
                    WHERE UPPER(c.estado) = UPPER(:estado)
                    ORDER BY c.fecha_factura DESC";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("estado", OracleDbType.Varchar2).Value = estado;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaCarteras.Add(MapearDetalleCompraCompleto(reader));
                        }
                    }
                }

                if (listaCarteras.Count > 0)
                    return new Response<DetalleCompra>(true, $"Se encontraron {listaCarteras.Count} registros con estado '{estado}'", null, listaCarteras);
                else
                    return new Response<DetalleCompra>(true, $"No hay registros con estado '{estado}'", null, listaCarteras);
            }
            catch (OracleException ex)
            {
                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener los registros: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPorFecha(DateTime fecha)
        {
            try
            {
                IList<DetalleCompra> listaCarteras = new List<DetalleCompra>();

                string sentencia = @"SELECT 
                    c.id_cartera, 
                    c.id_estudiante, 
                    c.fecha_factura, 
                    c.estado,
                    e.numero_identificacion,
                    e.nombres || ' ' || e.apellidos as nombre_completo,
                    comp.fecha_subida as fecha_comprobante
                    FROM CARTERA c
                    LEFT JOIN ESTUDIANTE e ON c.id_estudiante = e.id_estudiante
                    LEFT JOIN COMPROBANTES comp ON c.id_cartera = comp.id_cartera
                    WHERE TRUNC(c.fecha_factura) = TRUNC(:fecha_factura)
                    ORDER BY c.id_cartera DESC";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("fecha_factura", OracleDbType.Date).Value = fecha;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaCarteras.Add(MapearDetalleCompraCompleto(reader));
                        }
                    }
                }

                if (listaCarteras.Count > 0)
                    return new Response<DetalleCompra>(true, $"Se encontraron {listaCarteras.Count} registros para la fecha {fecha:dd/MM/yyyy}", null, listaCarteras);
                else
                    return new Response<DetalleCompra>(true, $"No hay registros para la fecha {fecha:dd/MM/yyyy}", null, listaCarteras);
            }
            catch (OracleException ex)
            {
                return new Response<DetalleCompra>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener los registros: {ex.Message}", null, null);
            }
        }

        public Response<string> GenerarCarteraDesdeReservas()
        {
            try
            {
                using (OracleConnection conexion = CrearConexion())
                {
                    conexion.Open();

                    using (OracleCommand comando = new OracleCommand("SP_GENERAR_CARTERA_DESDE_RESERVAS", conexion))
                    {
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.CommandTimeout = 300; 

                        OracleParameter paramResultado = new OracleParameter("p_resultado", OracleDbType.Varchar2, 500);
                        paramResultado.Direction = ParameterDirection.Output;
                        comando.Parameters.Add(paramResultado);

                        comando.ExecuteNonQuery();

                        string resultado = paramResultado.Value?.ToString() ?? "";

                        if (resultado.StartsWith("EXITOSO"))
                        {
                            string[] partes = resultado.Split('|');
                            string mensaje = $"✅ Cartera generada exitosamente:\n\n" +
                                           $"📋 Registros creados: {partes[1]}\n" +
                                           $"⚠ Registros duplicados (omitidos): {partes[2]}";

                            return new Response<string>(true, mensaje, resultado, null);
                        }
                        else
                        {
                            return new Response<string>(false, $"Error: {resultado}", null, null);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<string>(false, $"Error Oracle al generar cartera [{ex.Number}]:\n{ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<string>(false, $"Error al generar cartera:\n{ex.Message}", null, null);
            }
        }

        private DetalleCompra MapearDetalleCompraCompleto(OracleDataReader reader)
        {
            return new DetalleCompra
            {
                IdCartera = Convert.ToInt64(reader["id_cartera"]),
                IdEstudiante = LeerCampoNumericoOpcional(reader, "id_estudiante"),
                FechaFactura = LeerCampoFechaOpcional(reader, "fecha_factura"),
                Estado = LeerEstadoConDefault(reader, "estado"),
                DocumentoEstudiante = LeerCampoOpcional(reader, "numero_identificacion"),
                NombreEstudiante = reader["nombre_completo"] == DBNull.Value
                    ? "Desconocido"
                    : reader["nombre_completo"].ToString(),
                FechaComprobante = LeerCampoFechaOpcional(reader, "fecha_comprobante")
            };
        }
        private string LeerCampoOpcional(OracleDataReader reader, string nombreCampo)
        {
            return reader[nombreCampo] == DBNull.Value ? "" : reader[nombreCampo].ToString();
        }

        private long? LeerCampoNumericoOpcional(OracleDataReader reader, string nombreCampo)
        {
            return reader[nombreCampo] == DBNull.Value
                ? (long?)null
                : Convert.ToInt64(reader[nombreCampo]);
        }


        private DateTime? LeerCampoFechaOpcional(OracleDataReader reader, string nombreCampo)
        {
            return reader[nombreCampo] == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(reader[nombreCampo]);
        }


        private string LeerEstadoConDefault(OracleDataReader reader, string nombreCampo)
        {
            return reader[nombreCampo] == DBNull.Value || string.IsNullOrWhiteSpace(reader[nombreCampo].ToString())
                ? "PENDIENTE"
                : reader[nombreCampo].ToString();
        }


        private void AgregarParametroFechaOpcional(OracleCommand comando, string nombreParametro, DateTime? valor)
        {
            if (valor.HasValue)
                comando.Parameters.Add(nombreParametro, OracleDbType.Date).Value = valor.Value;
            else
                comando.Parameters.Add(nombreParametro, OracleDbType.Date).Value = DBNull.Value;
        }


        private Response<DetalleCompra> ValidarDetalleCompraParaInsertar(DetalleCompra entidad)
        {
            if (entidad == null)
                return new Response<DetalleCompra>(false, "Los datos de la cartera son requeridos", null, null);

            if (!entidad.IdEstudiante.HasValue || entidad.IdEstudiante.Value <= 0)
                return new Response<DetalleCompra>(false, "El ID del estudiante es requerido y debe ser mayor a cero", null, null);

            return new Response<DetalleCompra>(true, "", null, null);
        }


        private Response<DetalleCompra> ValidarDetalleCompraParaActualizar(DetalleCompra entidad)
        {
            if (entidad == null || entidad.IdCartera <= 0)
                return new Response<DetalleCompra>(false, "Datos inválidos para actualizar", null, null);

            return new Response<DetalleCompra>(true, "", null, null);
        }
    }
}