using System;

namespace ENTITY
{
    public class EstadisticaCarrera
    {
        public string Programa { get; set; }
        public int CantidadEstudiantes { get; set; }
        public decimal Porcentaje { get; set; }

        public EstadisticaCarrera()
        {
            Programa = string.Empty;
            CantidadEstudiantes = 0;
            Porcentaje = 0;
        }

        public EstadisticaCarrera(string programa, int cantidad, decimal porcentaje)
        {
            Programa = programa;
            CantidadEstudiantes = cantidad;
            Porcentaje = porcentaje;
        }
        public string ProgramaDisplay => !string.IsNullOrEmpty(Programa) ? Programa : "Sin programa";

        public string PorcentajeDisplay => $"{Porcentaje:F1}%";

        public override string ToString()
        {
            return $"{Programa}: {CantidadEstudiantes} estudiantes ({PorcentajeDisplay})";
        }
    }
}