using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using ENTITY;

namespace BLL
{
    public class DetalleCompraService
    {
        private readonly DetalleCompraRepository _detalleCompraRepository;

        public DetalleCompraService()
        {
            _detalleCompraRepository = new DetalleCompraRepository();
        }

        public DetalleCompraService(DetalleCompraRepository detalleCompraRepository)
        {
            _detalleCompraRepository = detalleCompraRepository ?? throw new ArgumentNullException(nameof(detalleCompraRepository));
        }


        public Response<DetalleCompra> Insertar(DetalleCompra cartera)
        {
            try
            {
                var validacion = ValidarDetalleCompraParaInsertar(cartera);
                if (!validacion.Exito)
                    return validacion;
                if (!cartera.FechaFactura.HasValue)
                    cartera.FechaFactura = DateTime.Now;

                if (string.IsNullOrWhiteSpace(cartera.Estado))
                    cartera.Estado = "PENDIENTE";

                cartera.Estado = cartera.Estado.ToUpper();

                return _detalleCompraRepository.Insertar(cartera);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error en el servicio al insertar la cartera: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> Actualizar(DetalleCompra cartera)
        {
            try
            {
                var validacion = ValidarDetalleCompraParaActualizar(cartera);
                if (!validacion.Exito)
                    return validacion;

                cartera.Estado = cartera.Estado.ToUpper();

                return _detalleCompraRepository.Actualizar(cartera);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error en el servicio al actualizar la cartera: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> Eliminar(int idCartera)
        {
            try
            {
                if (!ValidationHelper.ValidarId(idCartera))
                    return new Response<DetalleCompra>(false, "El ID de la cartera debe ser mayor a cero", null, null);

                var carteraExistente = _detalleCompraRepository.ObtenerPorId(idCartera);
                if (!carteraExistente.Exito || carteraExistente.Data == null)
                    return new Response<DetalleCompra>(false, "No se encontró la cartera con el ID especificado", null, null);

                return _detalleCompraRepository.Eliminar(idCartera);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error en el servicio al eliminar la cartera: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPorId(int idCartera)
        {
            try
            {
                if (!ValidationHelper.ValidarId(idCartera))
                    return new Response<DetalleCompra>(false, "El ID de la cartera debe ser mayor a cero", null, null);

                return _detalleCompraRepository.ObtenerPorId(idCartera);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error en el servicio al obtener la cartera: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerTodos()
        {
            try
            {
                return _detalleCompraRepository.ObtenerTodos();
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error en el servicio al obtener las carteras: {ex.Message}", null, null);
            }
        }


        public Response<DetalleCompra> ObtenerPorEstudiante(long idEstudiante)
        {
            try
            {
                if (!ValidationHelper.ValidarId(idEstudiante))
                    return new Response<DetalleCompra>(false, "El ID del estudiante debe ser mayor a cero", null, null);

                return _detalleCompraRepository.ObtenerPorEstudiante(idEstudiante);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener carteras del estudiante: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPorEstado(string estado)
        {
            try
            {
                if (!ValidationHelper.ValidarEstado(estado, ValidationHelper.EstadosCartera))
                    return new Response<DetalleCompra>(false, "Estado no válido. Use: 'PENDIENTE', 'PAGADO' o 'CANCELADO'", null, null);

                return _detalleCompraRepository.ObtenerPorEstado(estado);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener carteras por estado: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPorFecha(DateTime fecha)
        {
            try
            {
                return _detalleCompraRepository.ObtenerPorFecha(fecha);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener carteras por fecha: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPorRangoFechas(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                if (!ValidationHelper.ValidarRangoFechas(fechaInicio, fechaFin))
                    return new Response<DetalleCompra>(false, "La fecha de inicio no puede ser mayor a la fecha fin", null, null);

                var todasLasCarteras = _detalleCompraRepository.ObtenerTodos();

                if (!todasLasCarteras.Exito || todasLasCarteras.DataList == null)
                    return todasLasCarteras;

                var carterasEnRango = todasLasCarteras.DataList
                    .Where(c => c.FechaFactura.HasValue &&
                               c.FechaFactura.Value.Date >= fechaInicio.Date &&
                               c.FechaFactura.Value.Date <= fechaFin.Date)
                    .ToList();

                return new Response<DetalleCompra>(true,
                    $"Se encontraron {carterasEnRango.Count} carteras en el rango de fechas",
                    null,
                    carterasEnRango);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener carteras por rango de fechas: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> CambiarEstado(long idCartera, string nuevoEstado)
        {
            try
            {
                if (!ValidationHelper.ValidarId(idCartera))
                    return new Response<DetalleCompra>(false, "El ID de la cartera debe ser mayor a cero", null, null);

                if (!ValidationHelper.ValidarEstado(nuevoEstado, ValidationHelper.EstadosCartera))
                    return new Response<DetalleCompra>(false, "Estado no válido. Use: 'PENDIENTE', 'PAGADO' o 'CANCELADO'", null, null);

                var carteraExistente = _detalleCompraRepository.ObtenerPorId((int)idCartera);
                if (!carteraExistente.Exito || carteraExistente.Data == null)
                    return new Response<DetalleCompra>(false, "No se encontró la cartera con el ID especificado", null, null);

                var carteraActualizada = new DetalleCompra
                {
                    IdCartera = idCartera,
                    IdEstudiante = carteraExistente.Data.IdEstudiante,
                    FechaFactura = carteraExistente.Data.FechaFactura,
                    Estado = nuevoEstado.ToUpper()
                };

                return _detalleCompraRepository.Actualizar(carteraActualizada);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al cambiar estado: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> MarcarComoPagado(long idCartera)
        {
            try
            {
                if (!ValidationHelper.ValidarId(idCartera))
                    return new Response<DetalleCompra>(false, "El ID de la cartera debe ser mayor a cero", null, null);

                var carteraExistente = _detalleCompraRepository.ObtenerPorId((int)idCartera);
                if (!carteraExistente.Exito || carteraExistente.Data == null)
                    return new Response<DetalleCompra>(false, "No se encontró la cartera con el ID especificado", null, null);

                // ✅ Reglas de negocio para marcar como pagado
                if (carteraExistente.Data.Estado?.ToUpper() == "PAGADO")
                    return new Response<DetalleCompra>(false, "La cartera ya está marcada como pagada", null, null);

                if (carteraExistente.Data.Estado?.ToUpper() == "CANCELADO")
                    return new Response<DetalleCompra>(false, "No se puede marcar como pagado una cartera cancelada", null, null);

                return CambiarEstado(idCartera, "PAGADO");
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al marcar como pagado: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> Cancelar(long idCartera)
        {
            try
            {
                if (!ValidationHelper.ValidarId(idCartera))
                    return new Response<DetalleCompra>(false, "El ID de la cartera debe ser mayor a cero", null, null);

                var carteraExistente = _detalleCompraRepository.ObtenerPorId((int)idCartera);
                if (!carteraExistente.Exito || carteraExistente.Data == null)
                    return new Response<DetalleCompra>(false, "No se encontró la cartera con el ID especificado", null, null);

                // ✅ Reglas de negocio para cancelar
                if (carteraExistente.Data.Estado?.ToUpper() == "PAGADO")
                    return new Response<DetalleCompra>(false, "No se puede cancelar una cartera que ya ha sido pagada", null, null);

                if (carteraExistente.Data.Estado?.ToUpper() == "CANCELADO")
                    return new Response<DetalleCompra>(false, "La cartera ya está cancelada", null, null);

                return CambiarEstado(idCartera, "CANCELADO");
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al cancelar: {ex.Message}", null, null);
            }
        }


        public Response<DetalleCompra> ObtenerPendientesPorEstudiante(long idEstudiante)
        {
            try
            {
                if (!ValidationHelper.ValidarId(idEstudiante))
                    return new Response<DetalleCompra>(false, "El ID del estudiante debe ser mayor a cero", null, null);

                var todasLasCarteras = _detalleCompraRepository.ObtenerPorEstudiante(idEstudiante);

                if (!todasLasCarteras.Exito || todasLasCarteras.DataList == null)
                    return todasLasCarteras;

                var carterasPendientes = todasLasCarteras.DataList
                    .Where(c => c.Estado?.ToUpper() == "PENDIENTE")
                    .ToList();

                return new Response<DetalleCompra>(true,
                    $"Se encontraron {carterasPendientes.Count} carteras pendientes",
                    null,
                    carterasPendientes);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener carteras pendientes: {ex.Message}", null, null);
            }
        }

        public Response<DetalleCompra> ObtenerPagadasPorEstudiante(long idEstudiante)
        {
            try
            {
                if (!ValidationHelper.ValidarId(idEstudiante))
                    return new Response<DetalleCompra>(false, "El ID del estudiante debe ser mayor a cero", null, null);

                var todasLasCarteras = _detalleCompraRepository.ObtenerPorEstudiante(idEstudiante);

                if (!todasLasCarteras.Exito || todasLasCarteras.DataList == null)
                    return todasLasCarteras;

                var carterasPagadas = todasLasCarteras.DataList
                    .Where(c => c.Estado?.ToUpper() == "PAGADO")
                    .ToList();

                return new Response<DetalleCompra>(true,
                    $"Se encontraron {carterasPagadas.Count} carteras pagadas",
                    null,
                    carterasPagadas);
            }
            catch (Exception ex)
            {
                return new Response<DetalleCompra>(false, $"Error al obtener carteras pagadas: {ex.Message}", null, null);
            }
        }

        public Response<string> GenerarCarteraDesdeReservas()
        {
            try
            {
                return _detalleCompraRepository.GenerarCarteraDesdeReservas();
            }
            catch (Exception ex)
            {
                return new Response<string>(false, $"Error en el servicio: {ex.Message}", null, null);
            }
        }


        private Response<DetalleCompra> ValidarDetalleCompraParaInsertar(DetalleCompra cartera)
        {
            if (cartera == null)
                return new Response<DetalleCompra>(false, "Los datos de la cartera son requeridos", null, null);

            if (!cartera.IdEstudiante.HasValue || !ValidationHelper.ValidarId(cartera.IdEstudiante.Value))
                return new Response<DetalleCompra>(false, "El ID del estudiante es requerido", null, null);

            // Validar fecha no futura
            if (cartera.FechaFactura.HasValue && !ValidationHelper.ValidarFechaNoFutura(cartera.FechaFactura.Value))
                return new Response<DetalleCompra>(false, "La fecha de factura no puede ser futura", null, null);

            // Validar estado si viene informado
            if (!string.IsNullOrWhiteSpace(cartera.Estado) &&
                !ValidationHelper.ValidarEstado(cartera.Estado, ValidationHelper.EstadosCartera))
                return new Response<DetalleCompra>(false, "Estado no válido. Use: 'PENDIENTE', 'PAGADO' o 'CANCELADO'", null, null);

            return new Response<DetalleCompra>(true, "", null, null);
        }


        private Response<DetalleCompra> ValidarDetalleCompraParaActualizar(DetalleCompra cartera)
        {
            if (cartera == null || !ValidationHelper.ValidarId(cartera.IdCartera))
                return new Response<DetalleCompra>(false, "Datos inválidos para actualizar", null, null);

            var carteraExistente = _detalleCompraRepository.ObtenerPorId((int)cartera.IdCartera);
            if (!carteraExistente.Exito || carteraExistente.Data == null)
                return new Response<DetalleCompra>(false, "No se encontró la cartera con el ID especificado", null, null);

            if (!ValidationHelper.ValidarTextoRequerido(cartera.Estado))
                return new Response<DetalleCompra>(false, "El estado es requerido", null, null);

            if (!ValidationHelper.ValidarEstado(cartera.Estado, ValidationHelper.EstadosCartera))
                return new Response<DetalleCompra>(false, "Estado no válido. Use: 'PENDIENTE', 'PAGADO' o 'CANCELADO'", null, null);

            return new Response<DetalleCompra>(true, "", null, null);
        }
    }
}