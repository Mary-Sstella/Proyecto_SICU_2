using System;

namespace ENTITY
{
    public class DetalleCompra
    {
        public long IdCartera { get; set; }
        public long? IdEstudiante { get; set; }
        public DateTime? FechaFactura { get; set; }
        public string Estado { get; set; }
        public string DocumentoEstudiante { get; set; }
        public string NombreEstudiante { get; set; }
        public DateTime? FechaComprobante { get; set; }
        public DateTime FechaCompra
        {
            get => FechaFactura ?? DateTime.Now;
            set => FechaFactura = value;
        }

        public string CodigoCompra => IdCartera.ToString();
        public string FechaComidaFormateada => FechaFactura?.ToString("dd/MM/yyyy") ?? "Sin fecha";
        public string FechaCompraFormateada => FechaFactura?.ToString("dd/MM/yyyy HH:mm:ss") ?? "Sin fecha";
        public string FechaComprobanteFormateada => FechaComprobante?.ToString("dd/MM/yyyy HH:mm:ss") ?? "Sin comprobante";
        public string EstadoFacturaDisplay => string.IsNullOrWhiteSpace(Estado) ? "PENDIENTE" : Estado;
        public string EstadoFactura => Estado;
        public bool EsPendiente => Estado?.ToUpper() == "PENDIENTE";
        public bool EsPagada => Estado?.ToUpper() == "PAGADO";
        public int CantidadAlmuerzo => 1;
        public string PrecioUnitarioFormateado => "$0";
        public string MontoTotalFormateado => "$0";

        public DetalleCompra()
        {
            Estado = "PENDIENTE";
        }
    }
}