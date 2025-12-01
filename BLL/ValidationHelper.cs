using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace BLL
{
    public static class ValidationHelper
    {
        public static string NormalizarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return texto;

            texto = texto.Trim();

            var palabras = texto.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < palabras.Length; i++)
            {
                if (palabras[i].Length > 0)
                {
                    palabras[i] = char.ToUpper(palabras[i][0]) + palabras[i].Substring(1).ToLower();
                }
            }

            return string.Join(" ", palabras);
        }

        public static string NormalizarCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
                return correo;

            return correo.Trim().ToLower();
        }

        public static bool ValidarCorreoElectronico(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
                return false;

            try
            {
                string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return Regex.IsMatch(correo, patron, RegexOptions.IgnoreCase);
            }
            catch
            {
                return false;
            }
        }
        public static bool ValidarId(long id)
        {
            return id > 0;
        }
        public static bool ValidarId(int id)
        {
            return id > 0;
        }


        public static bool ValidarDocumento(long? documento)
        {
            return documento.HasValue && documento.Value > 0;
        }


        public static bool ValidarTextoRequerido(string texto)
        {
            return !string.IsNullOrWhiteSpace(texto);
        }

        public static bool ValidarFechaNoFutura(DateTime? fecha)
        {
            if (!fecha.HasValue)
                return true;

            return fecha.Value.Date <= DateTime.Now.Date;
        }

        public static bool ValidarRangoFechas(DateTime fechaInicio, DateTime fechaFin)
        {
            return fechaInicio <= fechaFin;
        }

        public static bool ValidarEstado(string estado, string[] estadosPermitidos)
        {
            if (string.IsNullOrWhiteSpace(estado))
                return false;

            return estadosPermitidos.Contains(estado.ToUpper());
        }

        public static readonly string[] EstadosReserva = { "PENDIENTE", "ENTREGADO" };
        public static readonly string[] EstadosCartera = { "PENDIENTE", "PAGADO", "CANCELADO" };
        public static readonly string[] TiposDocumento = { "CC", "TI", "CE" };
    }
}