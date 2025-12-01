using System;
using System.Collections.Generic;
using ENTITY;
using Oracle.ManagedDataAccess.Client;

namespace DAL
{
    public class ReservaRepository : BaseRepository, IRepository<Reserva>
    {

        public Response<Reserva> Insertar(Reserva entidad)
        {
            try
            {
                var validacion = ValidarReservaParaInsertar(entidad);
                if (!validacion.Exito)
                    return validacion;

                string sentencia = @"INSERT INTO RESERVAS
                    (id_reserva, id_estudiante, fecha, hora_inicio, hora_fin, 
                     lunes, martes, miercoles, jueves, viernes, numero_turno, estado)
                    VALUES 
                    (reserva_seq.NEXTVAL, :id_estudiante, :fecha, :hora_inicio, :hora_fin, 
                     :lunes, :martes, :miercoles, :jueves, :viernes, :numero_turno, :estado)
                    RETURNING id_reserva INTO :id_reserva_out";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int64).Value = entidad.IdEstudiante.Value;
                    AgregarParametroFechaOpcional(comando, "fecha", entidad.Fecha);
                    AgregarParametroOpcional(comando, "hora_inicio", entidad.HoraInicio, 10);
                    AgregarParametroOpcional(comando, "hora_fin", entidad.HoraFin, 10);

                    comando.Parameters.Add("lunes", OracleDbType.Varchar2, 2).Value = NormalizarSiNo(entidad.Lunes);
                    comando.Parameters.Add("martes", OracleDbType.Varchar2, 2).Value = NormalizarSiNo(entidad.Martes);
                    comando.Parameters.Add("miercoles", OracleDbType.Varchar2, 2).Value = NormalizarSiNo(entidad.Miercoles);
                    comando.Parameters.Add("jueves", OracleDbType.Varchar2, 2).Value = NormalizarSiNo(entidad.Jueves);
                    comando.Parameters.Add("viernes", OracleDbType.Varchar2, 2).Value = NormalizarSiNo(entidad.Viernes);
                    AgregarParametroNumericoOpcional(comando, "numero_turno", entidad.NumeroTurno);

                    string estado = string.IsNullOrWhiteSpace(entidad.Estado) ? "PENDIENTE" : entidad.Estado.ToUpper();
                    comando.Parameters.Add("estado", OracleDbType.Varchar2, 20).Value = estado;

                    OracleParameter paramId = new OracleParameter("id_reserva_out", OracleDbType.Int64);
                    paramId.Direction = System.Data.ParameterDirection.Output;
                    comando.Parameters.Add(paramId);

                    conexion.Open();
                    comando.ExecuteNonQuery();

                    long nuevoId = Convert.ToInt64(paramId.Value.ToString());
                    entidad.IdReserva = nuevoId;

                    return new Response<Reserva>(true, "Reserva insertada correctamente", entidad, null);
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1) 
                    return new Response<Reserva>(false, "Ya existe una reserva con estos datos", null, null);

                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al insertar la reserva: {ex.Message}", null, null);
            }
        }

        public Response<Reserva> Actualizar(Reserva entidad)
        {
            try
            {

                var validacion = ValidarReservaParaActualizar(entidad);
                if (!validacion.Exito)
                    return validacion;

                string sentencia = @"UPDATE RESERVAS SET 
                                    fecha = :fecha,
                                    hora_inicio = :hora_inicio,
                                    hora_fin = :hora_fin,
                                    lunes = :lunes,
                                    martes = :martes,
                                    miercoles = :miercoles,
                                    jueves = :jueves,
                                    viernes = :viernes,
                                    numero_turno = :numero_turno,
                                    estado = :estado 
                                    WHERE id_reserva = :id_reserva";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    AgregarParametroFechaOpcional(comando, "fecha", entidad.Fecha);
                    AgregarParametroOpcional(comando, "hora_inicio", entidad.HoraInicio);
                    AgregarParametroOpcional(comando, "hora_fin", entidad.HoraFin);

                    comando.Parameters.Add("lunes", OracleDbType.Varchar2).Value = NormalizarSiNo(entidad.Lunes);
                    comando.Parameters.Add("martes", OracleDbType.Varchar2).Value = NormalizarSiNo(entidad.Martes);
                    comando.Parameters.Add("miercoles", OracleDbType.Varchar2).Value = NormalizarSiNo(entidad.Miercoles);
                    comando.Parameters.Add("jueves", OracleDbType.Varchar2).Value = NormalizarSiNo(entidad.Jueves);
                    comando.Parameters.Add("viernes", OracleDbType.Varchar2).Value = NormalizarSiNo(entidad.Viernes);

                    AgregarParametroNumericoOpcional(comando, "numero_turno", entidad.NumeroTurno);

                    string estado = string.IsNullOrWhiteSpace(entidad.Estado) ? "PENDIENTE" : entidad.Estado.ToUpper();
                    comando.Parameters.Add("estado", OracleDbType.Varchar2).Value = estado;
                    comando.Parameters.Add("id_reserva", OracleDbType.Int64).Value = entidad.IdReserva;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<Reserva>(true, "Reserva actualizada correctamente", entidad, null);
                    else
                        return new Response<Reserva>(false, "No se encontró la reserva para actualizar", null, null);
                }
            }
            catch (OracleException ex)
            {
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al actualizar la reserva: {ex.Message}", null, null);
            }
        }

        public Response<Reserva> Eliminar(int id)
        {
            try
            {
                if (id <= 0)
                    return new Response<Reserva>(false, "El ID debe ser mayor a cero", null, null);

                string sentencia = "DELETE FROM RESERVAS WHERE id_reserva = :id_reserva";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_reserva", OracleDbType.Int64).Value = id;

                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                        return new Response<Reserva>(true, "Reserva eliminada correctamente", null, null);
                    else
                        return new Response<Reserva>(false, "No se encontró la reserva con el ID especificado", null, null);
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292) 
                    return new Response<Reserva>(false, "No se puede eliminar: la reserva está siendo utilizada", null, null);

                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al eliminar la reserva: {ex.Message}", null, null);
            }
        }

        public Response<Reserva> ObtenerPorId(int id)
        {
            try
            {
                if (id <= 0)
                    return new Response<Reserva>(false, "El ID debe ser mayor a cero", null, null);

                string sentencia = @"SELECT 
                    r.id_reserva, r.id_estudiante, r.fecha, r.hora_inicio, r.hora_fin, 
                    r.lunes, r.martes, r.miercoles, r.jueves, r.viernes,
                    r.numero_turno, r.estado,
                    e.nombres || ' ' || e.apellidos AS nombre_estudiante,
                    e.numero_identificacion AS documento_estudiante
                    FROM RESERVAS r
                    LEFT JOIN ESTUDIANTE e ON r.id_estudiante = e.id_estudiante
                    WHERE r.id_reserva = :id_reserva";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_reserva", OracleDbType.Int64).Value = id;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Reserva reserva = MapearReservaConEstudiante(reader);
                            return new Response<Reserva>(true, "Reserva encontrada", reserva, null);
                        }
                        else
                        {
                            return new Response<Reserva>(false, "No se encontró la reserva con el ID especificado", null, null);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al obtener la reserva: {ex.Message}", null, null);
            }
        }

        public Response<Reserva> ObtenerTodos()
        {
            try
            {
                IList<Reserva> listaReservas = new List<Reserva>();

                string sentencia = @"SELECT 
                    r.id_reserva, r.id_estudiante, r.fecha, r.hora_inicio, r.hora_fin, 
                    r.lunes, r.martes, r.miercoles, r.jueves, r.viernes,
                    r.numero_turno, r.estado,
                    e.nombres || ' ' || e.apellidos AS nombre_estudiante,
                    e.numero_identificacion AS documento_estudiante
                    FROM RESERVAS r
                    LEFT JOIN ESTUDIANTE e ON r.id_estudiante = e.id_estudiante
                    ORDER BY r.fecha DESC, r.id_reserva DESC";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaReservas.Add(MapearReservaConEstudiante(reader));
                        }
                    }
                }

                if (listaReservas.Count > 0)
                    return new Response<Reserva>(true, $"Se encontraron {listaReservas.Count} reservas", null, listaReservas);
                else
                    return new Response<Reserva>(true, "No hay reservas registradas", null, listaReservas);
            }
            catch (OracleException ex)
            {
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al obtener las reservas: {ex.Message}", null, null);
            }
        }

        public Response<Reserva> ObtenerPorEstudiante(long idEstudiante)
        {
            try
            {
                if (idEstudiante <= 0)
                    return new Response<Reserva>(false, "El ID del estudiante debe ser mayor a cero", null, null);

                IList<Reserva> listaReservas = new List<Reserva>();

                string sentencia = @"SELECT 
                    r.id_reserva, r.id_estudiante, r.fecha, r.hora_inicio, r.hora_fin, 
                    r.lunes, r.martes, r.miercoles, r.jueves, r.viernes,
                    r.numero_turno, r.estado,
                    e.nombres || ' ' || e.apellidos AS nombre_estudiante,
                    e.numero_identificacion AS documento_estudiante
                    FROM RESERVAS r
                    LEFT JOIN ESTUDIANTE e ON r.id_estudiante = e.id_estudiante
                    WHERE r.id_estudiante = :id_estudiante
                    ORDER BY r.fecha DESC";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("id_estudiante", OracleDbType.Int64).Value = idEstudiante;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaReservas.Add(MapearReservaConEstudiante(reader));
                        }
                    }
                }

                if (listaReservas.Count > 0)
                    return new Response<Reserva>(true, $"Se encontraron {listaReservas.Count} reservas del estudiante", null, listaReservas);
                else
                    return new Response<Reserva>(true, "El estudiante no tiene reservas", null, listaReservas);
            }
            catch (OracleException ex)
            {
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al obtener las reservas: {ex.Message}", null, null);
            }
        }

        public Response<Reserva> ObtenerPorFecha(DateTime fecha)
        {
            try
            {
                IList<Reserva> listaReservas = new List<Reserva>();

                string sentencia = @"SELECT 
                    r.id_reserva, r.id_estudiante, r.fecha, r.hora_inicio, r.hora_fin, 
                    r.lunes, r.martes, r.miercoles, r.jueves, r.viernes,
                    r.numero_turno, r.estado,
                    e.nombres || ' ' || e.apellidos AS nombre_estudiante,
                    e.numero_identificacion AS documento_estudiante
                    FROM RESERVAS r
                    LEFT JOIN ESTUDIANTE e ON r.id_estudiante = e.id_estudiante
                    WHERE TRUNC(r.fecha) = TRUNC(:fecha)
                    ORDER BY r.hora_inicio, r.id_reserva";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("fecha", OracleDbType.Date).Value = fecha;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaReservas.Add(MapearReservaConEstudiante(reader));
                        }
                    }
                }

                if (listaReservas.Count > 0)
                    return new Response<Reserva>(true, $"Se encontraron {listaReservas.Count} reservas para la fecha {fecha:dd/MM/yyyy}", null, listaReservas);
                else
                    return new Response<Reserva>(true, $"No hay reservas para la fecha {fecha:dd/MM/yyyy}", null, listaReservas);
            }
            catch (OracleException ex)
            {
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al obtener las reservas: {ex.Message}", null, null);
            }
        }

        public Response<Reserva> ObtenerPorEstado(string estado)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(estado))
                    return new Response<Reserva>(false, "El estado es requerido", null, null);

                IList<Reserva> listaReservas = new List<Reserva>();

                string sentencia = @"SELECT 
                    r.id_reserva, r.id_estudiante, r.fecha, r.hora_inicio, r.hora_fin, 
                    r.lunes, r.martes, r.miercoles, r.jueves, r.viernes,
                    r.numero_turno, r.estado,
                    e.nombres || ' ' || e.apellidos AS nombre_estudiante,
                    e.numero_identificacion AS documento_estudiante
                    FROM RESERVAS r
                    LEFT JOIN ESTUDIANTE e ON r.id_estudiante = e.id_estudiante
                    WHERE UPPER(r.estado) = UPPER(:estado)
                    ORDER BY r.fecha DESC";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    comando.Parameters.Add("estado", OracleDbType.Varchar2).Value = estado;
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaReservas.Add(MapearReservaConEstudiante(reader));
                        }
                    }
                }

                if (listaReservas.Count > 0)
                    return new Response<Reserva>(true, $"Se encontraron {listaReservas.Count} reservas con estado '{estado}'", null, listaReservas);
                else
                    return new Response<Reserva>(true, $"No hay reservas con estado '{estado}'", null, listaReservas);
            }
            catch (OracleException ex)
            {
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al obtener las reservas: {ex.Message}", null, null);
            }
        }

        public Response<Reserva> ObtenerPorDia(string dia)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dia))
                    return new Response<Reserva>(false, "El día es requerido", null, null);

                string columna = ObtenerColumnaDia(dia);
                if (string.IsNullOrWhiteSpace(columna))
                    return new Response<Reserva>(false, "Día inválido. Use: Lunes, Martes, Miercoles, Jueves o Viernes", null, null);

                IList<Reserva> listaReservas = new List<Reserva>();

                string sentencia = @"SELECT 
                    r.id_reserva, r.id_estudiante, r.fecha, r.hora_inicio, r.hora_fin, 
                    r.lunes, r.martes, r.miercoles, r.jueves, r.viernes,
                    r.numero_turno, r.estado,
                    e.nombres || ' ' || e.apellidos AS nombre_estudiante,
                    e.numero_identificacion AS documento_estudiante
                    FROM RESERVAS r
                    LEFT JOIN ESTUDIANTE e ON r.id_estudiante = e.id_estudiante
                    WHERE " + ObtenerCondicionDia(columna) + @"
                    ORDER BY r.fecha DESC, r.hora_inicio";

                using (OracleConnection conexion = CrearConexion())
                using (OracleCommand comando = new OracleCommand(sentencia, conexion))
                {
                    conexion.Open();

                    using (OracleDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaReservas.Add(MapearReservaConEstudiante(reader));
                        }
                    }
                }

                if (listaReservas.Count > 0)
                    return new Response<Reserva>(true, $"Se encontraron {listaReservas.Count} reservas para {dia}", null, listaReservas);
                else
                    return new Response<Reserva>(true, $"No hay reservas para {dia}", null, listaReservas);
            }
            catch (OracleException ex)
            {
                return new Response<Reserva>(false, $"Error en la base de datos: {ex.Message}", null, null);
            }
            catch (Exception ex)
            {
                return new Response<Reserva>(false, $"Error al obtener las reservas: {ex.Message}", null, null);
            }
        }
        private Reserva MapearReservaConEstudiante(OracleDataReader reader)
        {
            return new Reserva
            {
                IdReserva = Convert.ToInt64(reader["id_reserva"]),
                IdEstudiante = LeerCampoNumericoOpcional(reader, "id_estudiante"),
                Fecha = LeerCampoFechaOpcional(reader, "fecha"),
                HoraInicio = LeerCampoOpcional(reader, "hora_inicio"),
                HoraFin = LeerCampoOpcional(reader, "hora_fin"),
                Lunes = reader["lunes"]?.ToString() ?? "NO",
                Martes = reader["martes"]?.ToString() ?? "NO",
                Miercoles = reader["miercoles"]?.ToString() ?? "NO",
                Jueves = reader["jueves"]?.ToString() ?? "NO",
                Viernes = reader["viernes"]?.ToString() ?? "NO",
                NumeroTurno = reader["numero_turno"] == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(reader["numero_turno"]),
                Estado = reader["estado"] == DBNull.Value || string.IsNullOrWhiteSpace(reader["estado"].ToString())
                         ? "PENDIENTE"
                         : reader["estado"].ToString(),
                NombreEstudiante = reader["nombre_estudiante"] == DBNull.Value
                    ? "Sin nombre"
                    : reader["nombre_estudiante"].ToString(),
                DocumentoEstudiante = reader["documento_estudiante"] == DBNull.Value
                    ? "Sin documento"
                    : reader["documento_estudiante"].ToString()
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

        private string NormalizarSiNo(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return "NO";

            string v = valor.Trim().ToUpper();
            return (v == "SI" || v == "SÍ" || v == "S" || v == "YES" || v == "Y") ? "SI" : "NO";
        }

        private string ObtenerColumnaDia(string dia)
        {
            if (string.IsNullOrWhiteSpace(dia))
                return null;

            string diaLimpio = dia.Trim().ToUpper();

            switch (diaLimpio)
            {
                case "LUNES":
                    return "lunes";
                case "MARTES":
                    return "martes";
                case "MIERCOLES":
                case "MIÉRCOLES":
                    return "miercoles";
                case "JUEVES":
                    return "jueves";
                case "VIERNES":
                    return "viernes";
                default:
                    return null;
            }
        }

        private string ObtenerCondicionDia(string columnaDia)
        {
            // Solo permite columnas validadas por ObtenerColumnaDia
            // Esto previene SQL injection
            return $"r.{columnaDia} = 'SI'";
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
        private void AgregarParametroFechaOpcional(OracleCommand comando, string nombreParametro, DateTime? valor)
        {
            if (valor.HasValue)
                comando.Parameters.Add(nombreParametro, OracleDbType.Date).Value = valor.Value;
            else
                comando.Parameters.Add(nombreParametro, OracleDbType.Date).Value = DBNull.Value;
        }
        private void AgregarParametroNumericoOpcional(OracleCommand comando, string nombreParametro, int? valor)
        {
            if (valor.HasValue)
                comando.Parameters.Add(nombreParametro, OracleDbType.Int32).Value = valor.Value;
            else
                comando.Parameters.Add(nombreParametro, OracleDbType.Int32).Value = DBNull.Value;
        }

        private Response<Reserva> ValidarReservaParaInsertar(Reserva entidad)
        {
            if (entidad == null)
                return new Response<Reserva>(false, "Los datos de la reserva son requeridos", null, null);

            if (!entidad.IdEstudiante.HasValue || entidad.IdEstudiante.Value <= 0)
                return new Response<Reserva>(false, "El ID del estudiante es requerido y debe ser mayor a cero", null, null);

            return new Response<Reserva>(true, "", null, null);
        }

        private Response<Reserva> ValidarReservaParaActualizar(Reserva entidad)
        {
            if (entidad == null || entidad.IdReserva <= 0)
                return new Response<Reserva>(false, "Datos inválidos para actualizar", null, null);

            return new Response<Reserva>(true, "", null, null);
        }
    }
}