using System;
using System.Collections.Generic;

namespace ENTITY
{
    public class Reserva
    {
        public long IdReserva { get; set; }
        public long? IdEstudiante { get; set; }
        public DateTime? Fecha { get; set; }
        public string HoraInicio { get; set; }
        public string HoraFin { get; set; }
        public string Lunes { get; set; }
        public string Martes { get; set; }
        public string Miercoles { get; set; }
        public string Jueves { get; set; }
        public string Viernes { get; set; }
        public string Estado { get; set; }
        public string NombreEstudiante { get; set; }
        public string DocumentoEstudiante { get; set; }

        public int? NumeroTurno { get; set; }

        public DateTime FechaReserva
        {
            get { return Fecha ?? DateTime.Now; }
            set { Fecha = value; }
        }

        public string FechaReservaFormateada
        {
            get
            {
                if (!Fecha.HasValue)
                    return "Sin fecha";
                return Fecha.Value.ToString("dd/MM/yyyy");
            }
        }

        public string TurnoDisplay
        {
            get
            {
                if (NumeroTurno.HasValue)
                    return $"Turno {NumeroTurno.Value}";

                if (!string.IsNullOrWhiteSpace(HoraInicio) && !string.IsNullOrWhiteSpace(HoraFin))
                    return $"{HoraInicio} - {HoraFin}";

                return "Sin turno";
            }
        }

        public string FechaDisplay
        {
            get
            {
                if (!Fecha.HasValue)
                    return "Sin fecha";
                return Fecha.Value.ToString("dd/MM/yyyy");
            }
        }

        public string EstadoDisplay
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Estado))
                    return "PENDIENTE";
                return Estado;
            }
        }

        public string DiasDisplay
        {
            get
            {
                var dias = new List<string>();
                if (Lunes == "SI") dias.Add("Lunes");
                if (Martes == "SI") dias.Add("Martes");
                if (Miercoles == "SI") dias.Add("Miércoles");
                if (Jueves == "SI") dias.Add("Jueves");
                if (Viernes == "SI") dias.Add("Viernes");
                return dias.Count == 0 ? "Sin días" : string.Join(", ", dias);
            }
        }

        public Reserva()
        {
            Estado = "PENDIENTE";
        }
    }
}