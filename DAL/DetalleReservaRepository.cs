using System;
using System.Collections.Generic;
using ENTITY;
using Oracle.ManagedDataAccess.Client;

namespace DAL
{
    public class DetalleReservaRepository : BaseRepository
    {

        public Response<DetalleReserva> ObtenerTodos()
        {
            try
            {
                List<DetalleReserva> lista = new List<DetalleReserva>();

                string sentencia = @"SELECT 
                                    id_detalle, 
                                    id_reserva, 
                                    numero_identificacion, 
                                    nombre_estudiante, 
                                    fecha_comida, 
                                    dia_semana, 
                                    estado, 
                                    fecha_entrega, 
                                    numero_turno,
                                    asistio,
                                    fecha_hora_asistencia
                                FROM DETALLE_RESERVA
                                ORDER BY fecha_comida DESC, numero_turno ASC NULLS LAST";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    conexion.Open();
                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(MapearDetalleReserva(reader));
                        }
                    }
                }

                return new Response<DetalleReserva>(
                    true,
                    $"Se obtuvieron {lista.Count} registros",
                    null,
                    lista
                );
            }
            catch (Exception ex)
            {
                return new Response<DetalleReserva>(false, $"Error: {ex.Message}", null, null);
            }
        }
        public Response<DetalleReserva> ObtenerPorId(int id)
        {
            try
            {
                string sentencia = @"SELECT 
            id_detalle, 
            id_reserva, 
            numero_identificacion, 
            nombre_estudiante, 
            fecha_comida, 
            dia_semana, 
            estado, 
            fecha_entrega, 
            numero_turno,
            asistio,
            fecha_hora_asistencia
        FROM DETALLE_RESERVA 
        WHERE id_detalle = :id_detalle";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_detalle", OracleDbType.Int64).Value = id;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            DetalleReserva detalle = MapearDetalleReserva(reader);
                            return new Response<DetalleReserva>(true, "Detalle encontrado", detalle, null);
                        }
                        else
                        {
                            return new Response<DetalleReserva>(false, "No se encontró el detalle", null, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return new Response<DetalleReserva>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<DetalleReserva> ObtenerPorDocumento(long numeroDocumento)
        {
            try
            {
                if (numeroDocumento <= 0)
                    return new Response<DetalleReserva>(false,
                        "El documento debe ser mayor a cero", null, null);

                IList<DetalleReserva> lista = new List<DetalleReserva>();

                string sentencia = @"
                    SELECT 
                        dr.id_detalle, dr.id_reserva, dr.numero_identificacion,
                        dr.nombre_estudiante, dr.fecha_comida, dr.dia_semana,
                        dr.estado, dr.fecha_entrega, dr.numero_turno,
                        dr.asistio, dr.fecha_hora_asistencia
                    FROM DETALLE_RESERVA dr
                    WHERE dr.numero_identificacion = :numero_documento
                    ORDER BY dr.fecha_comida DESC";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("numero_documento", OracleDbType.Int64).Value = numeroDocumento;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(MapearDetalleReserva(reader));
                        }
                    }
                }

                if (lista.Count > 0)
                    return new Response<DetalleReserva>(true,
                        $"Se encontraron {lista.Count} reservas", null, lista);
                else
                    return new Response<DetalleReserva>(true,
                        "No se encontraron reservas", null, lista);
            }
            catch (Exception ex)
            {
                return new Response<DetalleReserva>(false,
                    $"Error: {ex.Message}", null, null);
            }
        }

        public Response<DetalleReserva> ObtenerPorFecha(DateTime fecha)
        {
            try
            {
                IList<DetalleReserva> lista = new List<DetalleReserva>();

                string sentencia = @"
                    SELECT 
                        dr.id_detalle, dr.id_reserva, dr.numero_identificacion,
                        dr.nombre_estudiante, dr.fecha_comida, dr.dia_semana,
                        dr.estado, dr.fecha_entrega, dr.numero_turno,
                        dr.asistio, dr.fecha_hora_asistencia
                    FROM DETALLE_RESERVA dr
                    WHERE TRUNC(dr.fecha_comida) = TRUNC(:fecha)
                    ORDER BY dr.numero_turno ASC NULLS LAST";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("fecha", OracleDbType.Date).Value = fecha;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(MapearDetalleReserva(reader));
                        }
                    }
                }

                if (lista.Count > 0)
                    return new Response<DetalleReserva>(true,
                        $"Se encontraron {lista.Count} reservas para {fecha:dd/MM/yyyy}", null, lista);
                else
                    return new Response<DetalleReserva>(true,
                        $"No hay reservas para {fecha:dd/MM/yyyy}", null, lista);
            }
            catch (Exception ex)
            {
                return new Response<DetalleReserva>(false,
                    $"Error: {ex.Message}", null, null);
            }
        }

        public Response<DetalleReserva> Actualizar(DetalleReserva entidad)
        {
            try
            {
                if (entidad == null || entidad.IdDetalle <= 0)
                    return new Response<DetalleReserva>(false,
                        "Datos inválidos", null, null);

                string sentencia = @"
                    UPDATE DETALLE_RESERVA SET 
                        estado = :estado,
                        fecha_entrega = :fecha_entrega,
                        numero_turno = :numero_turno
                    WHERE id_detalle = :id_detalle";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("estado", OracleDbType.Varchar2, 20).Value =
                        entidad.Estado?.ToUpper() ?? "PENDIENTE";

                    if (entidad.FechaEntrega.HasValue)
                        comando.Parameters.Add("fecha_entrega", OracleDbType.Date).Value =
                            entidad.FechaEntrega.Value;
                    else
                        comando.Parameters.Add("fecha_entrega", OracleDbType.Date).Value = DBNull.Value;

                    if (entidad.NumeroTurno.HasValue)
                        comando.Parameters.Add("numero_turno", OracleDbType.Int32).Value =
                            entidad.NumeroTurno.Value;
                    else
                        comando.Parameters.Add("numero_turno", OracleDbType.Int32).Value = DBNull.Value;

                    comando.Parameters.Add("id_detalle", OracleDbType.Int64).Value = entidad.IdDetalle;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<DetalleReserva>(true,
                            "Detalle actualizado correctamente", entidad, null);
                    else
                        return new Response<DetalleReserva>(false,
                            "No se encontró el detalle para actualizar", null, null);
                }
            }
            catch (Exception ex)
            {
                return new Response<DetalleReserva>(false,
                    $"Error al actualizar: {ex.Message}", null, null);
            }
        }

        public Response<string> AsignarTurnosFecha(DateTime fecha)
        {
            try
            {
                string sentencia = @"
                    DECLARE
                        v_contador NUMBER := 1;
                    BEGIN
                        -- Asignar turnos consecutivos a las reservas pendientes de la fecha
                        FOR rec IN (
                            SELECT id_detalle
                            FROM DETALLE_RESERVA
                            WHERE TRUNC(fecha_comida) = TRUNC(:fecha)
                              AND estado = 'PENDIENTE'
                            ORDER BY id_detalle
                        ) LOOP
                            UPDATE DETALLE_RESERVA
                            SET numero_turno = v_contador
                            WHERE id_detalle = rec.id_detalle;
                            
                            v_contador := v_contador + 1;
                        END LOOP;
                        
                        COMMIT;
                    END;";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.CommandType = System.Data.CommandType.Text;
                    comando.Parameters.Add("fecha", OracleDbType.Date).Value = fecha;

                    conexion.Open();
                    comando.ExecuteNonQuery();

                    return new Response<string>(true,
                        $"Turnos asignados correctamente para {fecha:dd/MM/yyyy}", null, null);
                }
            }
            catch (Exception ex)
            {
                return new Response<string>(false,
                    $"Error al asignar turnos: {ex.Message}", null, null);
            }
        }

        private DetalleReserva MapearDetalleReserva(OracleDataReader reader)
        {
            return new DetalleReserva
            {
                IdDetalle = Convert.ToInt64(reader["id_detalle"]),
                IdReserva = Convert.ToInt64(reader["id_reserva"]),
                NumeroIdentificacion = Convert.ToInt64(reader["numero_identificacion"]),
                NombreEstudiante = reader["nombre_estudiante"].ToString(),
                FechaComida = Convert.ToDateTime(reader["fecha_comida"]),
                DiaSemana = reader["dia_semana"].ToString(),
                Estado = reader["estado"] == DBNull.Value ? "PENDIENTE" : reader["estado"].ToString(),
                FechaEntrega = reader["fecha_entrega"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["fecha_entrega"]),
                NumeroTurno = reader["numero_turno"] == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(reader["numero_turno"]),
                Asistio = reader["asistio"] == DBNull.Value ? "NO" : reader["asistio"].ToString(),
                FechaHoraAsistencia = reader["fecha_hora_asistencia"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["fecha_hora_asistencia"])
            };
        }

        public Response<DetalleReserva> MarcarAsistencia(long idDetalle)
        {
            try
            {
                string sentencia = @"UPDATE DETALLE_RESERVA 
            SET asistio = 'SI',
                fecha_hora_asistencia = SYSDATE
            WHERE id_detalle = :id_detalle";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_detalle", OracleDbType.Int64).Value = idDetalle;
                    conexion.Open();

                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<DetalleReserva>(true, "Asistencia registrada", null, null);
                    else
                        return new Response<DetalleReserva>(false, "No se encontró la reserva", null, null);
                }
            }
            catch (Exception ex)
            {
                return new Response<DetalleReserva>(false, $"Error: {ex.Message}", null, null);
            }
        }

        public Response<string> ProcesarInasistenciasDia(DateTime fecha)
        {
            try
            {
                using (OracleConnection conexion = CrearConexion())
                {
                    using (OracleCommand comando = new OracleCommand("SP_PROCESAR_INASISTENCIAS_DIA", conexion))
                    {
                        comando.CommandType = System.Data.CommandType.StoredProcedure;
                        comando.Parameters.Add("p_fecha", OracleDbType.Date).Value = fecha;

                        conexion.Open();
                        comando.ExecuteNonQuery();

                        return new Response<string>(true,
                            $"Inasistencias procesadas correctamente para {fecha:dd/MM/yyyy}",
                            null, null);
                    }
                }
            }
            catch (Exception ex)
            {
                return new Response<string>(false, $"Error: {ex.Message}", null, null);
            }
        }
    }
}