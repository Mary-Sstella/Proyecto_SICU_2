using System;

namespace ENTITY
{
    public class DetalleReserva
    {
        public long IdDetalle { get; set; }
        public long IdReserva { get; set; }
        public long NumeroIdentificacion { get; set; }
        public string NombreEstudiante { get; set; }
        public DateTime FechaComida { get; set; }
        public string DiaSemana { get; set; }
        public string Estado { get; set; }
        public DateTime? FechaEntrega { get; set; }
        public int? NumeroTurno { get; set; }
        public string Asistio { get; set; } 
        public DateTime? FechaHoraAsistencia { get; set; }
        public string FechaComidaFormateada => FechaComida.ToString("dd/MM/yyyy");
        public string EstadoDisplay => string.IsNullOrWhiteSpace(Estado) ? "PENDIENTE" : Estado;
        public string NumeroTurnoDisplay => NumeroTurno.HasValue ? NumeroTurno.Value.ToString() : "Sin asignar";
        public bool EsPendiente => Estado?.ToUpper() == "PENDIENTE";
        public bool EsEntregado => Estado?.ToUpper() == "ENTREGADO";

        public DateTime Fecha
        {
            get => FechaComida;
            set => FechaComida = value;
        }

        public bool AsistioReal => Asistio?.ToUpper() == "SI";
        public string AsistenciaDisplay => string.IsNullOrWhiteSpace(Asistio) ? "NO" : Asistio;
        public string FechaHoraAsistenciaFormateada =>
            FechaHoraAsistencia.HasValue
                ? FechaHoraAsistencia.Value.ToString("dd/MM/yyyy HH:mm:ss")
                : "Sin registro";
        public DetalleReserva()
        {
            Estado = "PENDIENTE";
            Asistio = "NO";
        }
    }
}