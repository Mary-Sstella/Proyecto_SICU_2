using System;

namespace ENTITY
{
    public class Comprobante
    {

        public int IdComprobante { get; set; }
        public int IdCartera { get; set; }
        public int IdEstudiante { get; set; }
        public long NumeroIdentificacion { get; set; }
        public string NombreArchivo { get; set; }
        public string UrlComprobante { get; set; }
        public string ArchivoIdDrive { get; set; }
        public string TipoArchivo { get; set; }

        public int TamanoArchivo { get; set; }

        public string ChecksumMD5 { get; set; }
        public string TelegramUserId { get; set; }
        public string TelegramChatId { get; set; }
        public DateTime FechaSubida { get; set; }
        public char ValidacionAutomatica { get; set; }
        public int? ScoreValidacion { get; set; }
        public string ObservacionesValidacion { get; set; }

        public string TamanoArchivoFormateado
        {
            get
            {
                if (TamanoArchivo < 1024)
                    return $"{TamanoArchivo} bytes";
                else if (TamanoArchivo < 1024 * 1024)
                    return $"{TamanoArchivo / 1024.0:F2} KB";
                else
                    return $"{TamanoArchivo / (1024.0 * 1024.0):F2} MB";
            }
        }

        public string FechaSubidaFormateada => FechaSubida.ToString("dd/MM/yyyy HH:mm");

        public string EstadoValidacion
        {
            get
            {
                return ValidacionAutomatica == '1' ? "Validado" : "Pendiente";
            }
        }

        public string ColorValidacion
        {
            get
            {
                return ValidacionAutomatica == '1' ? "#10B981" : "#F59E0B";
            }
        }

        public bool TieneComprobante => !string.IsNullOrEmpty(UrlComprobante);

        public string IconoValidacion
        {
            get
            {
                return ValidacionAutomatica == '1' ? "✓" : "⏳";
            }
        }

        public Comprobante()
        {
            FechaSubida = DateTime.Now;
            ValidacionAutomatica = '0';
        }
    }
}