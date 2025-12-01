using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ENTITY
{
    public class AuxiliarCarrera
    {
        public long IdAuxiliarCarrera { get; set; }
        public long? Documento { get; set; }
        public string Programa { get; set; }
        public string CorreoInstitucional { get; set; }

        public string Lunes { get; set; }
        public string Martes { get; set; }
        public string Miercoles { get; set; }
        public string Jueves { get; set; }
        public string Viernes { get; set; }

        public string DocumentoDisplay
        {
            get
            {
                if (!Documento.HasValue || Documento.Value <= 0)
                    return "Sin documento";
                return Documento.Value.ToString();
            }
        }
    }
}