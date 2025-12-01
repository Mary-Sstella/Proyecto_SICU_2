using System;

public class Estudiante
{
    public long IdEstudiante { get; set; }
    public long? NumeroIdentificacion { get; set; }
    public string TipoIdentificacion { get; set; }
    public string Nombres { get; set; }
    public string Apellidos { get; set; }
    public string CorreoPersonal { get; set; }
    public string CorreoInstitucional { get; set; }
    public string Programa { get; set; }
    public string Estado { get; set; }
    public int ContadorInasistencias { get; set; }
    public int LimiteInasistencias { get; set; }
    public DateTime? FechaUltimaInasistencia { get; set; }

    public string NombreCompleto => $"{Nombres} {Apellidos}".Trim();

    public string DocumentoDisplay =>
        !NumeroIdentificacion.HasValue || NumeroIdentificacion.Value <= 0
            ? "Sin documento"
            : NumeroIdentificacion.Value.ToString();

    public string EstadoDisplay => string.IsNullOrWhiteSpace(Estado) ? "ACTIVO" : Estado;

    public bool EsActivo => Estado?.ToUpper() == "ACTIVO";

    public bool EsInactivo => Estado?.ToUpper() == "INACTIVO";

    public string InasistenciasDisplay =>
        $"{ContadorInasistencias}/{LimiteInasistencias}";

    public Estudiante()
    {
        Estado = "ACTIVO";
        ContadorInasistencias = 0;
        LimiteInasistencias = 3;
    }
}