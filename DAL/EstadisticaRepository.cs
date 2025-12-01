using ENTITY;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace DAL
{
    public class EstadisticaRepository : IRepository<object>
    {
        private readonly Conection conexion;

        public EstadisticaRepository()
        {
            conexion = new Conection();
        }
        public Response<EstadisticaCarrera> ObtenerEstudiantesPorCarrera()
        {
            Response<EstadisticaCarrera> response = new Response<EstadisticaCarrera>();
            List<EstadisticaCarrera> estadisticas = new List<EstadisticaCarrera>();

            try
            {
                using (OracleConnection conn = conexion.CrearConexion())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            PROGRAMA,
                            COUNT(*) as CANTIDAD
                        FROM ESTUDIANTE
                        WHERE ESTADO = 'ACTIVO'
                          AND PROGRAMA IS NOT NULL
                          AND UPPER(TRIM(PROGRAMA)) != 'BENEFICIADO'
                        GROUP BY PROGRAMA
                        ORDER BY CANTIDAD DESC";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            int totalEstudiantes = 0;

                            while (reader.Read())
                            {
                                int cantidad = Convert.ToInt32(reader["CANTIDAD"]);
                                totalEstudiantes += cantidad;

                                estadisticas.Add(new EstadisticaCarrera
                                {
                                    Programa = reader["PROGRAMA"].ToString(),
                                    CantidadEstudiantes = cantidad,
                                    Porcentaje = 0 
                                });
                            }

                            if (totalEstudiantes > 0)
                            {
                                foreach (var est in estadisticas)
                                {
                                    est.Porcentaje = Math.Round(
                                        (decimal)est.CantidadEstudiantes / totalEstudiantes * 100,
                                        2
                                    );
                                }
                            }
                        }
                    }
                }

                response.Exito = true;
                response.DataList = estadisticas;
                response.Mensaje = $"Se obtuvieron {estadisticas.Count} programas académicos";
            }
            catch (OracleException ex)
            {
                response.Exito = false;
                response.Mensaje = $"Error de base de datos: {ex.Message}";
                Console.WriteLine($"OracleException en ObtenerEstudiantesPorCarrera: {ex.Message}");
            }
            catch (Exception ex)
            {
                response.Exito = false;
                response.Mensaje = $"Error al obtener estadísticas por carrera: {ex.Message}";
                Console.WriteLine($"Exception en ObtenerEstudiantesPorCarrera: {ex.Message}");
            }

            return response;
        }


        public Response<EstadisticaDiaSemana> ObtenerReservasPorDia()
        {
            Response<EstadisticaDiaSemana> response = new Response<EstadisticaDiaSemana>();
            List<EstadisticaDiaSemana> estadisticas = new List<EstadisticaDiaSemana>();

            try
            {
                using (OracleConnection conn = conexion.CrearConexion())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            DIA_SEMANA,
                            COUNT(*) as TOTAL_RESERVAS
                        FROM DETALLE_RESERVA
                        WHERE ESTADO IN ('PENDIENTE', 'ENTREGADO')
                        GROUP BY DIA_SEMANA
                        ORDER BY 
                            CASE DIA_SEMANA
                                WHEN 'LUNES' THEN 1
                                WHEN 'MARTES' THEN 2
                                WHEN 'MIERCOLES' THEN 3
                                WHEN 'MIÉRCOLES' THEN 3
                                WHEN 'JUEVES' THEN 4
                                WHEN 'VIERNES' THEN 5
                                ELSE 6
                            END";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string diaSemana = reader["DIA_SEMANA"].ToString().Trim();
                                int cantidad = Convert.ToInt32(reader["TOTAL_RESERVAS"]);
                                int orden = EstadisticaDiaSemana.ObtenerOrden(diaSemana);

                                estadisticas.Add(new EstadisticaDiaSemana
                                {
                                    DiaSemana = diaSemana,
                                    CantidadReservas = cantidad,
                                    Orden = orden
                                });
                            }
                        }
                    }
                }

                estadisticas = estadisticas.OrderBy(e => e.Orden).ToList();

                response.Exito = true;
                response.DataList = estadisticas;
                response.Mensaje = $"Se obtuvieron estadísticas de {estadisticas.Count} días";
            }
            catch (OracleException ex)
            {
                response.Exito = false;
                response.Mensaje = $"Error de base de datos: {ex.Message}";
                Console.WriteLine($"OracleException en ObtenerReservasPorDia: {ex.Message}");
            }
            catch (Exception ex)
            {
                response.Exito = false;
                response.Mensaje = $"Error al obtener estadísticas por día: {ex.Message}";
                Console.WriteLine($"Exception en ObtenerReservasPorDia: {ex.Message}");
            }

            return response;
        }

        public Response<object> Actualizar(object entidad)
        {
            throw new NotImplementedException("Este repositorio solo consulta estadísticas");
        }

        public Response<object> Eliminar(int id)
        {
            throw new NotImplementedException("Este repositorio solo consulta estadísticas");
        }

        public Response<object> Insertar(object entidad)
        {
            throw new NotImplementedException("Este repositorio solo consulta estadísticas");
        }

        public Response<object> ObtenerPorId(int id)
        {
            throw new NotImplementedException("Este repositorio solo consulta estadísticas");
        }

        public Response<object> ObtenerTodos()
        {
            throw new NotImplementedException("Use ObtenerEstudiantesPorCarrera o ObtenerReservasPorDia");
        }
    }
}