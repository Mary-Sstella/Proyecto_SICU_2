using DAL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BLL
{
    public class EstadisticaService
    {
        private readonly EstadisticaRepository _repository;

        public EstadisticaService()
        {
            _repository = new EstadisticaRepository();
        }
        public Response<EstadisticaCarrera> ObtenerEstudiantesPorCarrera()
        {
            try
            {
                var resultado = _repository.ObtenerEstudiantesPorCarrera();

                if (!resultado.Exito)
                {
                    return resultado;
                }

                if (resultado.DataList == null || resultado.DataList.Count == 0)
                {
                    return new Response<EstadisticaCarrera>
                    {
                        Exito = true,
                        DataList = new List<EstadisticaCarrera>(),
                        Mensaje = "No hay estudiantes activos con programas asignados"
                    };
                }
                Console.WriteLine($"Estadísticas por Carrera:");
                foreach (var est in resultado.DataList)
                {
                    Console.WriteLine($"   • {est.Programa}: {est.CantidadEstudiantes} estudiantes ({est.PorcentajeDisplay})");
                }

                return resultado;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en EstadisticaService.ObtenerEstudiantesPorCarrera: {ex.Message}");
                return new Response<EstadisticaCarrera>
                {
                    Exito = false,
                    Mensaje = $"Error en el servicio de estadísticas: {ex.Message}",
                    DataList = new List<EstadisticaCarrera>()
                };
            }
        }

        public Response<EstadisticaDiaSemana> ObtenerReservasPorDia()
        {
            try
            {
                var resultado = _repository.ObtenerReservasPorDia();

                if (!resultado.Exito)
                {
                    return resultado;
                }
                if (resultado.DataList == null || resultado.DataList.Count == 0)
                {
                    return new Response<EstadisticaDiaSemana>
                    {
                        Exito = true,
                        DataList = new List<EstadisticaDiaSemana>(),
                        Mensaje = "No hay reservas registradas en el sistema"
                    };
                }
                var listaCompleta = CompletarDiasSemana(resultado.DataList.ToList());
                resultado.DataList = listaCompleta;

                Console.WriteLine($"Estadísticas por Día:");
                foreach (var dia in resultado.DataList)
                {
                    Console.WriteLine($"   • {dia.DiaSemanaDisplay}: {dia.CantidadReservas} reservas");
                }

                return resultado;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en EstadisticaService.ObtenerReservasPorDia: {ex.Message}");
                return new Response<EstadisticaDiaSemana>
                {
                    Exito = false,
                    Mensaje = $"Error en el servicio de estadísticas: {ex.Message}",
                    DataList = new List<EstadisticaDiaSemana>()
                };
            }
        }
        public async Task<(Response<EstadisticaCarrera> carreras, Response<EstadisticaDiaSemana> dias)> ObtenerTodasEstadisticasAsync()
        {
            return await Task.Run(() =>
            {
                var carreras = ObtenerEstudiantesPorCarrera();
                var dias = ObtenerReservasPorDia();
                return (carreras, dias);
            });
        }

        private List<EstadisticaDiaSemana> CompletarDiasSemana(List<EstadisticaDiaSemana> estadisticas)
        {
            var diasCompletos = new List<EstadisticaDiaSemana>();
            string[] diasSemana = { "LUNES", "MARTES", "MIERCOLES", "JUEVES", "VIERNES" };

            for (int i = 0; i < diasSemana.Length; i++)
            {
                string dia = diasSemana[i];
                var existente = estadisticas.FirstOrDefault(e =>
                    e.DiaSemana.Trim().ToUpper() == dia);

                if (existente != null)
                {
                    diasCompletos.Add(existente);
                }
                else
                {
                    diasCompletos.Add(new EstadisticaDiaSemana
                    {
                        DiaSemana = dia,
                        CantidadReservas = 0,
                        Orden = i + 1
                    });
                }
            }

            return diasCompletos.OrderBy(d => d.Orden).ToList();
        }

        public int ObtenerTotalEstudiantesActivos()
        {
            try
            {
                var resultado = _repository.ObtenerEstudiantesPorCarrera();

                if (resultado.Exito && resultado.DataList != null)
                {
                    return resultado.DataList.Sum(e => e.CantidadEstudiantes);
                }

                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener total de estudiantes: {ex.Message}");
                return 0;
            }
        }
        public int ObtenerTotalReservas()
        {
            try
            {
                var resultado = _repository.ObtenerReservasPorDia();

                if (resultado.Exito && resultado.DataList != null)
                {
                    return resultado.DataList.Sum(d => d.CantidadReservas);
                }

                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener total de reservas: {ex.Message}");
                return 0;
            }
        }
        public EstadisticaDiaSemana ObtenerDiaConMasReservas()
        {
            try
            {
                var resultado = _repository.ObtenerReservasPorDia();

                if (resultado.Exito && resultado.DataList != null && resultado.DataList.Count > 0)
                {
                    return resultado.DataList
                        .OrderByDescending(d => d.CantidadReservas)
                        .FirstOrDefault();
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener día con más reservas: {ex.Message}");
                return null;
            }
        }
        public EstadisticaCarrera ObtenerCarreraConMasEstudiantes()
        {
            try
            {
                var resultado = _repository.ObtenerEstudiantesPorCarrera();

                if (resultado.Exito && resultado.DataList != null && resultado.DataList.Count > 0)
                {
                    return resultado.DataList
                        .OrderByDescending(c => c.CantidadEstudiantes)
                        .FirstOrDefault();
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener carrera con más estudiantes: {ex.Message}");
                return null;
            }
        }
    }
}