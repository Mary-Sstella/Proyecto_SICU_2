using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ENTITY
{
    public class AuxiliarBeneficiados
    {
        public long IdAuxiliarExcel { get; set; }
        public long? IdEstudiante { get; set; }
        public long? NumeroIdentificacion { get; set; }
        public string TipoIdentificacion { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string CorreoPersonal { get; set; }
        public string CorreoInstitucional { get; set; }

        public string Lunes { get; set; }
        public string Martes { get; set; }
        public string Miercoles { get; set; }
        public string Jueves { get; set; }
        public string Viernes { get; set; }

        public string NombreCompleto
        {
            get
            {
                return $"{Nombre} {Apellidos}".Trim();
            }
        }

        public string DocumentoDisplay
        {
            get
            {
                if (!NumeroIdentificacion.HasValue || NumeroIdentificacion.Value <= 0)
                    return "Sin documento";
                return NumeroIdentificacion.Value.ToString();
            }
        }
    }
}