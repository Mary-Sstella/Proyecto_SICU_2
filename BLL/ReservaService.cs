using DAL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL
{
    public class ReservaService
    {
        private readonly DetalleReservaRepository _detalleRepository;

        public ReservaService()
        {
            _detalleRepository = new DetalleReservaRepository();
        }
        public Response<DetalleReserva> ObtenerTodos()
        {
            return _detalleRepository.ObtenerTodos();
        }
        public Response<DetalleReserva> ObtenerPorEstudiante(long numeroDocumento)
        {
            try
            {
                if (numeroDocumento <= 0)
                    return new Response<DetalleReserva>(false,
                        "El documento debe ser mayor a cero", null, null);

                return _detalleRepository.ObtenerPorDocumento(numeroDocumento);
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
                return _detalleRepository.ObtenerPorFecha(fecha);
            }
            catch (Exception ex)
            {
                return new Response<DetalleReserva>(false,
                    $"Error: {ex.Message}", null, null);
            }
        }
        public Response<string> AsignarTurnosPorFecha(DateTime fecha)
        {
            try
            {
                return _detalleRepository.AsignarTurnosFecha(fecha);
            }
            catch (Exception ex)
            {
                return new Response<string>(false,
                    $"Error: {ex.Message}", null, null);
            }
        }
        public Response<DetalleReserva> MarcarComoEntregado(long idDetalle)
        {
            try
            {
                if (idDetalle <= 0)
                    return new Response<DetalleReserva>(false,
                        "El ID debe ser mayor a cero", null, null);

                var detalle = _detalleRepository.ObtenerPorId((int)idDetalle);

                if (!detalle.Exito || detalle.Data == null)
                    return new Response<DetalleReserva>(false,
                        "No se encontró la reserva", null, null);

                if (detalle.Data.Estado?.ToUpper() == "ENTREGADO")
                    return new Response<DetalleReserva>(false,
                        "Esta reserva ya fue entregada", null, null);

                detalle.Data.Estado = "ENTREGADO";
                detalle.Data.FechaEntrega = DateTime.Now;

                return _detalleRepository.Actualizar(detalle.Data);
            }
            catch (Exception ex)
            {
                return new Response<DetalleReserva>(false,
                    $"Error: {ex.Message}", null, null);
            }
        }

        public Response<DetalleReserva> ObtenerPendientesPorFecha(DateTime fecha)
        {
            try
            {
                var resultado = _detalleRepository.ObtenerPorFecha(fecha);

                if (!resultado.Exito || resultado.DataList == null)
                    return resultado;

                var pendientes = resultado.DataList
                    .Where(d => d.Estado?.ToUpper() == "PENDIENTE")
                    .ToList();

                return new Response<DetalleReserva>(
                    true,
                    $"Se encontraron {pendientes.Count} reservas pendientes",
                    null,
                    pendientes
                );
            }
            catch (Exception ex)
            {
                return new Response<DetalleReserva>(false,
                    $"Error: {ex.Message}", null, null);
            }
        }
    }
}