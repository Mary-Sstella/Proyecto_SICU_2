using System;
using System.IO;
using System.Security.Cryptography;
using DAL;
using ENTITY;

namespace BLL
{
    public class ComprobanteService
    {
        private readonly ComprobanteRepository _repository;

        public ComprobanteService()
        {
            _repository = new ComprobanteRepository();
        }
        public ComprobanteService(ComprobanteRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }
        public Response<Comprobante> SubirComprobante(
             int idCartera,
             int idEstudiante,
             long numeroIdentificacion,
             string rutaArchivo)
        {
            try
            {
                var validacion = ValidarArchivoParaSubir(idCartera, idEstudiante, rutaArchivo);
                if (!validacion.Exito)
                    return validacion;
                byte[] archivoBytes = File.ReadAllBytes(rutaArchivo);
                string nombreArchivo = Path.GetFileName(rutaArchivo);
                long tamanoArchivoLong = new FileInfo(rutaArchivo).Length;
                var validacionTamano = ValidarTamanoArchivo(tamanoArchivoLong);
                if (!validacionTamano.Exito)
                    return validacionTamano;

                int tamanoArchivo = (int)tamanoArchivoLong;
                string checksum = CalcularMD5(archivoBytes);
                string tipoArchivo = DeterminarTipoArchivo(nombreArchivo);
                var comprobante = new Comprobante
                {
                    IdCartera = idCartera,
                    IdEstudiante = idEstudiante,
                    NumeroIdentificacion = numeroIdentificacion,
                    NombreArchivo = nombreArchivo,
                    UrlComprobante = ConvertirABase64(archivoBytes),
                    TipoArchivo = tipoArchivo,
                    TamanoArchivo = tamanoArchivo,
                    ChecksumMD5 = checksum,
                    FechaSubida = DateTime.Now,
                    ValidacionAutomatica = '0'
                };
                var resultadoInsercion = _repository.Insertar(comprobante);

                if (!resultadoInsercion.Exito)
                {
                    return resultadoInsercion;
                }
                try
                {
                    var detalleCompraService = new DetalleCompraService();
                    var resultadoActualizacion = detalleCompraService.MarcarComoPagado(idCartera);

                    if (resultadoActualizacion.Exito)
                    {
                        Console.WriteLine($"Cartera {idCartera} marcada como PAGADO exitosamente");
                        return new Response<Comprobante>(
                            true,
                            "Comprobante subido exitosamente y cartera marcada como PAGADO",
                            resultadoInsercion.Data,
                            null);
                    }
                    else
                    {
                        Console.WriteLine($"Advertencia: Comprobante subido pero no se pudo actualizar estado de cartera: {resultadoActualizacion.Mensaje}");
                        return new Response<Comprobante>(
                            true,
                            $"Comprobante subido pero advertencia: {resultadoActualizacion.Mensaje}",
                            resultadoInsercion.Data,
                            null);
                    }
                }
                catch (Exception exActualizacion)
                {
                    Console.WriteLine($"Error al actualizar estado de cartera: {exActualizacion.Message}");
                    return new Response<Comprobante>(
                        true,
                        $"Comprobante subido pero no se pudo actualizar el estado: {exActualizacion.Message}",
                        resultadoInsercion.Data,
                        null);
                }
            }
            catch (Exception ex)
            {
                return new Response<Comprobante>(
                    false,
                    $"Error al subir comprobante: {ex.Message}",
                    null,
                  null);
            }
        }

        public Response<Comprobante> ObtenerPorIdCartera(int idCartera)
        {
            try
            {
                if (!ValidationHelper.ValidarId(idCartera))
                    return new Response<Comprobante>(false, "El ID de la cartera debe ser mayor a cero", null, null);

                return _repository.ObtenerPorIdCartera(idCartera);
            }
            catch (Exception ex)
            {
                return new Response<Comprobante>(false, $"Error al obtener comprobante: {ex.Message}", null, null);
            }
        }


        public byte[] DescargarComprobante(string urlComprobante)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(urlComprobante))
                    return null;
                if (urlComprobante.StartsWith("data:"))
                {
                    string base64 = urlComprobante.Split(',')[1];
                    return Convert.FromBase64String(base64);
                }
                return Convert.FromBase64String(urlComprobante);
            }
            catch
            {
                return null;
            }
        }


        public bool ValidarPDF(string rutaArchivo)
        {
            try
            {
                if (!File.Exists(rutaArchivo))
                    return false;

                byte[] bytes = File.ReadAllBytes(rutaArchivo);
                if (bytes.Length < 5)
                    return false;

                string header = System.Text.Encoding.ASCII.GetString(bytes, 0, 5);
                return header == "%PDF-";
            }
            catch
            {
                return false;
            }
        }

        private Response<Comprobante> ValidarArchivoParaSubir(int idCartera, int idEstudiante, string rutaArchivo)
        {
            if (!ValidationHelper.ValidarId(idCartera))
                return new Response<Comprobante>(false, "El ID de la cartera debe ser mayor a cero", null, null);

            if (!ValidationHelper.ValidarId(idEstudiante))
                return new Response<Comprobante>(false, "El ID del estudiante debe ser mayor a cero", null, null);

            if (!ValidationHelper.ValidarTextoRequerido(rutaArchivo))
                return new Response<Comprobante>(false, "La ruta del archivo es requerida", null, null);

            if (!File.Exists(rutaArchivo))
                return new Response<Comprobante>(false, "El archivo no existe", null, null);

            return new Response<Comprobante>(true, "", null, null);
        }

        private Response<Comprobante> ValidarTamanoArchivo(long tamano)
        {
            const long TAMANO_MAXIMO = int.MaxValue; 

            if (tamano > TAMANO_MAXIMO)
            {
                long tamanoMaximoMB = TAMANO_MAXIMO / (1024 * 1024);
                return new Response<Comprobante>(
                    false,
                    $"El archivo es demasiado grande. Tamaño máximo: {tamanoMaximoMB} MB",
                    null,
                    null);
            }

            return new Response<Comprobante>(true, "", null, null);
        }

        private string CalcularMD5(byte[] archivoBytes)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(archivoBytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        private string ConvertirABase64(byte[] bytes)
        {
            return Convert.ToBase64String(bytes);
        }


        private string DeterminarTipoArchivo(string nombreArchivo)
        {
            string extension = Path.GetExtension(nombreArchivo).ToLower();

            switch (extension)
            {
                case ".pdf":
                    return "application/pdf";
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";
                case ".png":
                    return "image/png";
                case ".gif":
                    return "image/gif";
                default:
                    return "application/octet-stream";
            }
        }
    }
}