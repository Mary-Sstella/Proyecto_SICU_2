using DAL;
using ENTITY;
using System;

namespace BLL
{
    public class AsistenciaService
    {
        private readonly DetalleReservaRepository _detalleRepository;

        public AsistenciaService()
        {
            _detalleRepository = new DetalleReservaRepository();
        }
        public Response<DetalleReserva> MarcarAsistenciaYEntrega(long idDetalle)
        {
            try
            {
                var resultadoAsistencia = _detalleRepository.MarcarAsistencia(idDetalle);

                if (!resultadoAsistencia.Exito)
                    return resultadoAsistencia;

                var detalle = _detalleRepository.ObtenerPorId((int)idDetalle);

                if (!detalle.Exito || detalle.Data == null)
                    return new Response<DetalleReserva>(false, "No se pudo obtener el detalle", null, null);

                detalle.Data.Estado = "ENTREGADO";
                detalle.Data.FechaEntrega = DateTime.Now;

                return _detalleRepository.Actualizar(detalle.Data);
            }
            catch (Exception ex)
            {
                return new Response<DetalleReserva>(false, $"Error: {ex.Message}", null, null);
            }
        }
        public Response<string> ProcesarInasistenciasDia(DateTime? fecha = null)
        {
            try
            {
                DateTime fechaProceso = fecha ?? DateTime.Today;

                return _detalleRepository.ProcesarInasistenciasDia(fechaProceso);
            }
            catch (Exception ex)
            {
                return new Response<string>(false, $"Error: {ex.Message}", null, null);
            }
        }
    }
}