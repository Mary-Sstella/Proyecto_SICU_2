using System;

namespace ENTITY
{
    public class EstadisticaDiaSemana
    {
        public string DiaSemana { get; set; }
        public int CantidadReservas { get; set; }
        public int Orden { get; set; }

        public EstadisticaDiaSemana()
        {
            DiaSemana = string.Empty;
            CantidadReservas = 0;
            Orden = 0;
        }

        public EstadisticaDiaSemana(string diaSemana, int cantidad, int orden)
        {
            DiaSemana = diaSemana;
            CantidadReservas = cantidad;
            Orden = orden;
        }

        // Propiedad para mostrar el día capitalizado
        public string DiaSemanaDisplay
        {
            get
            {
                if (string.IsNullOrEmpty(DiaSemana))
                    return "Sin día";

                // Capitalizar solo la primera letra
                string dia = DiaSemana.Trim().ToUpper();
                if (dia.Length > 0)
                {
                    return char.ToUpper(dia[0]) + dia.Substring(1).ToLower();
                }
                return dia;
            }
        }

        // Método estático para obtener el orden según el día
        public static int ObtenerOrden(string diaSemana)
        {
            if (string.IsNullOrEmpty(diaSemana))
                return 6;

            string dia = diaSemana.Trim().ToUpper();

            switch (dia)
            {
                case "LUNES":
                    return 1;
                case "MARTES":
                    return 2;
                case "MIERCOLES":
                case "MIÉRCOLES":
                    return 3;
                case "JUEVES":
                    return 4;
                case "VIERNES":
                    return 5;
                default:
                    return 6;
            }
        }

        public override string ToString()
        {
            return $"{DiaSemanaDisplay}: {CantidadReservas} reservas";
        }
    }
}