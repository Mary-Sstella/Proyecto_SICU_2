using System;
using System.IO;
using System.Net;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using PdfiumViewer;
using System.Drawing;
using System.Drawing.Imaging;

namespace GUI.View
{
    public partial class VisorComprobanteView : Window
    {
        private string urlComprobante;
        private string nombreArchivo;
        private string tipoArchivo;
        private byte[] archivoDescargado;
        private double zoomLevel = 2.0;
        private PdfDocument pdfDocument;
        private int paginaActualPdf = 0;

        public VisorComprobanteView(string url, string nombre, string tipo)
        {
            InitializeComponent();

            urlComprobante = url;
            nombreArchivo = nombre ?? "comprobante";
            tipoArchivo = tipo ?? "";
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                panelCargando.Visibility = Visibility.Visible;
                panelError.Visibility = Visibility.Collapsed;

                txtSubtitulo.Text = $"Archivo: {nombreArchivo}";

                // Verificar si la URL es de Google Drive
                if (EsUrlGoogleDrive(urlComprobante))
                {
                    string urlDescarga = ConvertirUrlDriveADescarga(urlComprobante);

                    using (WebClient client = new WebClient())
                    {
                        archivoDescargado = await client.DownloadDataTaskAsync(urlDescarga);
                    }
                }
                // Si es Base64, decodificar directamente
                else if (EsBase64(urlComprobante))
                {
                    archivoDescargado = Convert.FromBase64String(LimpiarBase64(urlComprobante));
                }
                else
                {
                    // Descargar el archivo desde URL normal
                    using (WebClient client = new WebClient())
                    {
                        archivoDescargado = await client.DownloadDataTaskAsync(urlComprobante);
                    }
                }

                // Mostrar info del archivo
                txtInfoArchivo.Text = $"Tamaño: {FormatearTamano(archivoDescargado.Length)}";

                // Determinar el tipo y mostrar
                if (EsImagen(tipoArchivo))
                {
                    MostrarImagen();
                }
                else if (EsPDF(tipoArchivo) || EsPDFPorContenido(archivoDescargado))
                {
                    MostrarPDF();
                }
                else
                {
                    MostrarImagen();
                }

                panelCargando.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                panelCargando.Visibility = Visibility.Collapsed;
                panelError.Visibility = Visibility.Visible;
                txtError.Text = $"Error al cargar: {ex.Message}";

                MessageBox.Show($"No se pudo cargar el comprobante:\n\n{ex.Message}\n\n" +
                              $"Si el archivo está en Google Drive, asegúrate de que esté configurado como público.",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private bool EsPDFPorContenido(byte[] bytes)
        {
            if (bytes == null || bytes.Length < 5)
                return false;

            string header = System.Text.Encoding.ASCII.GetString(bytes, 0, Math.Min(5, bytes.Length));
            return header == "%PDF-";
        }

        private bool EsUrlGoogleDrive(string url)
        {
            if (string.IsNullOrEmpty(url))
                return false;

            return url.Contains("drive.google.com") ||
                   url.Contains("docs.google.com");
        }

        private string ConvertirUrlDriveADescarga(string url)
        {
            string fileId = ExtraerIdDrive(url);

            if (string.IsNullOrEmpty(fileId))
            {
                throw new Exception("No se pudo extraer el ID del archivo de Google Drive");
            }

            return $"https://drive.google.com/uc?export=download&id={fileId}";
        }

        private string ExtraerIdDrive(string url)
        {
            try
            {
                if (url.Contains("/file/d/"))
                {
                    int startIndex = url.IndexOf("/file/d/") + 8;
                    int endIndex = url.IndexOf("/", startIndex);

                    if (endIndex > startIndex)
                        return url.Substring(startIndex, endIndex - startIndex);
                    else
                        return url.Substring(startIndex);
                }

                if (url.Contains("?id="))
                {
                    int startIndex = url.IndexOf("?id=") + 4;
                    int endIndex = url.IndexOf("&", startIndex);

                    if (endIndex > startIndex)
                        return url.Substring(startIndex, endIndex - startIndex);
                    else
                        return url.Substring(startIndex);
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        private bool EsBase64(string contenido)
        {
            if (string.IsNullOrEmpty(contenido))
                return false;

            if (contenido.StartsWith("data:"))
                return true;

            try
            {
                string limpio = contenido.Replace("\n", "").Replace("\r", "").Trim();

                if (limpio.Length % 4 != 0)
                    return false;

                Convert.FromBase64String(limpio.Substring(0, Math.Min(100, limpio.Length)));
                return true;
            }
            catch
            {
                return false;
            }
        }

        private string LimpiarBase64(string base64)
        {
            if (base64.StartsWith("data:"))
            {
                int commaIndex = base64.IndexOf(',');
                if (commaIndex > 0)
                    return base64.Substring(commaIndex + 1);
            }
            return base64;
        }

        private void MostrarImagen()
        {
            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.StreamSource = new MemoryStream(archivoDescargado);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();

                imgComprobante.Source = bitmap;

                // Resetear zoom
                zoomLevel = 1.0;
                imageScaleTransform.ScaleX = 1.0;
                imageScaleTransform.ScaleY = 1.0;

                scrollViewerImagen.Visibility = Visibility.Visible;
                pdfHost.Visibility = Visibility.Collapsed;

                ActualizarTextoZoom();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al mostrar imagen: {ex.Message}");
            }
        }

        private void MostrarPDF()
        {
            try
            {
                pdfDocument = PdfDocument.Load(new MemoryStream(archivoDescargado));
                RenderizarPaginaPdf(0);

                pdfHost.Visibility = Visibility.Visible;
                scrollViewerImagen.Visibility = Visibility.Collapsed;

                ActualizarTextoZoom();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al mostrar PDF: {ex.Message}");
            }
        }

        private void RenderizarPaginaPdf(int numeroPagina)
        {
            if (pdfDocument == null || numeroPagina < 0 || numeroPagina >= pdfDocument.PageCount)
                return;

            paginaActualPdf = numeroPagina;

            int dpi = (int)(96 * zoomLevel);
            using (var imagen = pdfDocument.Render(numeroPagina, dpi, dpi, false))
            {
                BitmapImage bitmapImage = ConvertirImagenABitmapImage(imagen);
                imgPdf.Source = bitmapImage;
            }
        }

        private BitmapImage ConvertirImagenABitmapImage(System.Drawing.Image imagen)
        {
            using (var memory = new MemoryStream())
            {
                imagen.Save(memory, ImageFormat.Png);
                memory.Position = 0;

                var bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memory;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();
                bitmapImage.Freeze();

                return bitmapImage;
            }
        }

        private bool EsImagen(string tipo)
        {
            if (string.IsNullOrEmpty(tipo))
                return false;

            tipo = tipo.ToLower();
            return tipo.Contains("image") ||
                   tipo.Contains("jpg") ||
                   tipo.Contains("jpeg") ||
                   tipo.Contains("png") ||
                   tipo.Contains("gif") ||
                   tipo.Contains("bmp");
        }

        private bool EsPDF(string tipo)
        {
            if (string.IsNullOrEmpty(tipo))
                return false;

            return tipo.ToLower().Contains("pdf");
        }

        private string FormatearTamano(long bytes)
        {
            if (bytes < 1024)
                return $"{bytes} bytes";
            else if (bytes < 1024 * 1024)
                return $"{bytes / 1024.0:F2} KB";
            else
                return $"{bytes / (1024.0 * 1024.0):F2} MB";
        }

        private void BtnZoomIn_Click(object sender, RoutedEventArgs e)
        {
            if (zoomLevel < 3.0)
            {
                zoomLevel += 0.25;

                if (pdfDocument != null)
                {
                    RenderizarPaginaPdf(paginaActualPdf);
                }
                else
                {
                    AplicarZoom();
                }
                ActualizarTextoZoom();
            }
        }

        private void BtnZoomOut_Click(object sender, RoutedEventArgs e)
        {
            if (zoomLevel > 0.25)
            {
                zoomLevel -= 0.25;

                if (pdfDocument != null)
                {
                    RenderizarPaginaPdf(paginaActualPdf);
                }
                else
                {
                    AplicarZoom();
                }
                ActualizarTextoZoom();
            }
        }
        private void ActualizarTextoZoom()
        {
            txtZoom.Text = $"{(int)(zoomLevel * 100)}%";
        }

        private void AplicarZoom()
        {
            imageScaleTransform.ScaleX = zoomLevel;
            imageScaleTransform.ScaleY = zoomLevel;
        }

        private void BtnDescargar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (archivoDescargado == null || archivoDescargado.Length == 0)
                {
                    MessageBox.Show("No hay archivo para descargar",
                                  "Advertencia",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.FileName = nombreArchivo;

                if (EsPDF(tipoArchivo))
                    saveDialog.Filter = "PDF Files (.pdf)|.pdf|All Files (.)|.";
                else
                    saveDialog.Filter = "Image Files (.jpg;.jpeg;.png)|.jpg;.jpeg;.png|All Files (.)|.";

                if (saveDialog.ShowDialog() == true)
                {
                    File.WriteAllBytes(saveDialog.FileName, archivoDescargado);

                    MessageBox.Show($"Archivo guardado exitosamente en:\n\n{saveDialog.FileName}",
                                  "Éxito",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el archivo:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            if (pdfDocument != null)
            {
                pdfDocument.Dispose();
                pdfDocument = null;
            }

            imgComprobante.Source = null;
            imgPdf.Source = null;
        }
    }
}