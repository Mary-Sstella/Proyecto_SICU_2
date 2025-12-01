using System.Linq;

namespace BLL
{

    public static class DocumentoHelper
    {
        public static string LimpiarDocumento(string documento)
        {
            if (string.IsNullOrWhiteSpace(documento))
                return "";
            return documento.Replace(".", "")
                           .Replace(",", "")
                           .Replace(" ", "")
                           .Replace("-", "")
                           .Replace("'", "")
                           .Trim();
        }

        public static bool EsDocumentoValido(string documento)
        {
            if (string.IsNullOrWhiteSpace(documento))
                return false;
            return documento.All(char.IsDigit) &&
                   documento.Length >= 6 &&
                   documento.Length <= 11;
        }
        public static bool LimpiarYValidarDocumento(string documento, out string documentoLimpio)
        {
            documentoLimpio = LimpiarDocumento(documento);
            return EsDocumentoValido(documentoLimpio);
        }
    }
}