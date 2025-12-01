using BLL;
using ENTITY;
using ExcelDataReader;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace GUI.View
{
    public partial class ImportarCarrerasExcel : System.Windows.Window
    {
        private System.Data.DataTable datosExcel;
        private AuxiliarCarreraService carreraService;

        public bool DatosImportados { get; private set; }

        public ImportarCarrerasExcel()
        {
            InitializeComponent();
            carreraService = new AuxiliarCarreraService();
            DatosImportados = false;

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }

        private void BtnSeleccionarArchivo_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Excel Workbook|*.xlsx|Excel 97-2003 Workbook|*.xls|Todos los archivos Excel|*.xls;*.xlsx", 
                Title = "Seleccionar archivo de Excel"
            };

            if (ofd.ShowDialog() == true)
            {
                try
                {
                    this.Cursor = System.Windows.Input.Cursors.Wait;
                    txtArchivoSeleccionado.Text = ofd.FileName;

                    using (var stream = File.Open(ofd.FileName, FileMode.Open, FileAccess.Read))
                    {
                        using (IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream))
                        {
                            var dataSet = reader.AsDataSet(new ExcelDataSetConfiguration()
                            {
                                ConfigureDataTable = (tableReader) => new ExcelDataTableConfiguration()
                                {
                                    UseHeaderRow = true
                                }
                            });

                            datosExcel = dataSet.Tables[0];
                            dgVistaPrevia.ItemsSource = datosExcel.DefaultView;
                            PersonalizarNombresColumnas();
                            txtTotalRegistros.Text = $"{datosExcel.Rows.Count} registros cargados";
                            btnImportarDatos.IsEnabled = true;

                            MessageBox.Show($"Archivo cargado exitosamente.\n\n" +
                                          $"Se encontraron {datosExcel.Rows.Count} registros.",
                                          "Éxito",
                                          MessageBoxButton.OK,
                                          MessageBoxImage.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al leer el archivo de Excel:\n\n{ex.Message}",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                    LimpiarDatos();
                }
                finally
                {
                    this.Cursor = System.Windows.Input.Cursors.Arrow;
                }
            }
        }

        private void PersonalizarNombresColumnas()
        {
            if (datosExcel == null || datosExcel.Columns.Count < 8)
                return;

            try
            {
                var nombresColumnas = new Dictionary<int, string>
        {
            { 0, "Documento" },
            { 1, "Programa" },
            { 2, "Correo institucional" },
            { 3, "Lunes" },
            { 4, "Martes" },
            { 5, "Miercoles" },
            { 6, "Jueves" },
            { 7, "Viernes" }
        };

                foreach (var item in nombresColumnas)
                {
                    int indice = item.Key;
                    string nuevoNombre = item.Value;

                    if (datosExcel.Columns[indice].ColumnName != nuevoNombre)
                    {
                        datosExcel.Columns[indice].ColumnName = nuevoNombre;
                    }
                }
                dgVistaPrevia.ItemsSource = null;
                dgVistaPrevia.ItemsSource = datosExcel.DefaultView;
            }
            catch (DuplicateNameException)
            {
                Console.WriteLine("Las columnas ya están personalizadas");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al personalizar columnas:\n\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
            }
        }

        private async void BtnImportarDatos_Click(object sender, RoutedEventArgs e)
        {
            if (datosExcel == null || datosExcel.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para importar.",
                              "Advertencia",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"¿Estás seguro que deseas importar {datosExcel.Rows.Count} carreras a la base de datos?\n\n" +
                "El proceso realizará:\n" +
                "  • Importación a AUXILIAR_CARRERA\n" +
                "  • Actualización de programas en ESTUDIANTE\n" +
                "  • Actualización de correos institucionales",
                "Confirmar Importación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                btnImportarDatos.IsEnabled = false;
                btnSeleccionarArchivo.IsEnabled = false;
                btnCancelar.IsEnabled = false;

                progressBar.Visibility = Visibility.Visible;
                txtProgreso.Visibility = Visibility.Visible;
                borderProgreso.Visibility = Visibility.Visible;

                try
                {
                    this.Cursor = System.Windows.Input.Cursors.Wait;

                    int exitosos = 0;
                    int fallidos = 0;
                    List<string> errores = new List<string>();
                    int total = datosExcel.Rows.Count;

                    // FASE 1: IMPORTAR A AUXILIAR_CARRERA
                    txtProgreso.Text = "Fase 1/2: Importando datos a tabla auxiliar...";

                    for (int i = 0; i < datosExcel.Rows.Count; i++)
                    {
                        DataRow row = datosExcel.Rows[i];

                        int progreso = i + 1;
                        progressBar.Value = (progreso * 50.0) / total;
                        txtProgreso.Text = $"Fase 1/2: Procesando {progreso} de {total} carreras...";
                        txtEstadoActual.Text = $"✓ Exitosos: {exitosos}  |  ✗ Fallidos: {fallidos}";

                        await System.Windows.Threading.Dispatcher.Yield();

                        try
                        {
                            string documentoOriginal = row[0]?.ToString()?.Trim() ?? "";
                            string documentoLimpio = LimpiarDocumento(documentoOriginal);

                            AuxiliarCarrera carrera = new AuxiliarCarrera
                            {
                                Documento = string.IsNullOrWhiteSpace(documentoLimpio) ? (long?)null : Convert.ToInt64(documentoLimpio),
                                Programa = row[1]?.ToString()?.Trim() ?? "",
                                CorreoInstitucional = row[2]?.ToString()?.Trim() ?? "",
                                Lunes = row[3]?.ToString()?.Trim() ?? "",
                                Martes = row[4]?.ToString()?.Trim() ?? "",
                                Miercoles = row[5]?.ToString()?.Trim() ?? "",
                                Jueves = row[6]?.ToString()?.Trim() ?? "",
                                Viernes = row[7]?.ToString()?.Trim() ?? ""
                            };

                            if (!carrera.Documento.HasValue || string.IsNullOrWhiteSpace(carrera.Programa))
                            {
                                fallidos++;
                                errores.Add($"Fila {i + 1}: Datos incompletos (documento o programa faltante)");
                                continue;
                            }

                            if (!EsDocumentoValido(documentoLimpio))
                            {
                                fallidos++;
                                errores.Add($"Fila {i + 1}: Documento inválido '{documentoOriginal}'");
                                continue;
                            }

                            var resultado = await carreraService.InsertarAsync(carrera);

                            if (resultado.Exito)
                            {
                                exitosos++;
                            }
                            else
                            {
                                fallidos++;
                                errores.Add($"Fila {i + 1}: {resultado.Mensaje}");
                            }
                        }
                        catch (Exception ex)
                        {
                            fallidos++;
                            errores.Add($"Fila {i + 1}: {ex.Message}");
                        }
                    }

                    // FASE 2: PROCESAR Y ACTUALIZAR ESTUDIANTES

                    if (exitosos > 0)
                    {
                        progressBar.Value = 50;
                        txtProgreso.Text = "Fase 2/2: Actualizando programas en estudiantes...";
                        txtEstadoActual.Text = "Procesando en la base de datos...";

                        progressBar.IsIndeterminate = true;

                        await Task.Delay(500);

                        try
                        {
                            var resultadoProceso = await carreraService.ProcesarCarrerasCompletoAsync();

                            progressBar.IsIndeterminate = false;
                            progressBar.Value = 100;
                            txtProgreso.Text = "Proceso completado exitosamente";

                            await Task.Delay(500);

                            this.Cursor = System.Windows.Input.Cursors.Arrow;

                            if (resultadoProceso.Exito)
                            {
                                string mensajeFinal = $"---------------------------------\n" +
                                                    $"   IMPORTACIÓN COMPLETA\n" +
                                                    $"------------------------------------\n\n" +
                                                    $"FASE 1 - Importación Excel:\n" +
                                                    $" Exitosos: {exitosos}\n" +
                                                    $" Fallidos: {fallidos}\n" +
                                                    $" Total: {total}\n\n" +
                                                    $"FASE 2 - Procesamiento:\n" +
                                                    resultadoProceso.Mensaje.Replace("Proceso completado exitosamente:\n\n", "");

                                if (errores.Count > 0 && errores.Count <= 5)
                                {
                                    mensajeFinal += $"\n\nErrores encontrados:\n";
                                    foreach (var error in errores)
                                    {
                                        mensajeFinal += $"  • {error}\n";
                                    }
                                }
                                else if (errores.Count > 5)
                                {
                                    mensajeFinal += $"\n\nSe encontraron {errores.Count} errores en la importación";
                                }

                                MessageBox.Show(mensajeFinal,
                                              "Importación Exitosa",
                                              MessageBoxButton.OK,
                                              MessageBoxImage.Information);

                                DatosImportados = true;
                                this.DialogResult = true;
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show($"Error en la Fase 2:\n\n{resultadoProceso.Mensaje}\n\n" +
                                              "Los datos se importaron a AUXILIAR_CARRERA pero no se procesaron completamente.",
                                              "Error en Procesamiento",
                                              MessageBoxButton.OK,
                                              MessageBoxImage.Error);

                                btnImportarDatos.IsEnabled = true;
                                btnSeleccionarArchivo.IsEnabled = true;
                                btnCancelar.IsEnabled = true;
                                OcultarBarraProgreso();
                            }
                        }
                        catch (Exception exProceso)
                        {
                            progressBar.IsIndeterminate = false;
                            this.Cursor = System.Windows.Input.Cursors.Arrow;

                            MessageBox.Show($"Error al procesar los datos:\n\n{exProceso.Message}\n\n" +
                                          "Los datos se importaron a AUXILIAR_CARRERA pero el procesamiento falló.",
                                          "Error en Fase 2",
                                          MessageBoxButton.OK,
                                          MessageBoxImage.Error);

                            btnImportarDatos.IsEnabled = true;
                            btnSeleccionarArchivo.IsEnabled = true;
                            btnCancelar.IsEnabled = true;
                            OcultarBarraProgreso();
                        }
                    }
                    else
                    {
                        this.Cursor = System.Windows.Input.Cursors.Arrow;

                        MessageBox.Show($"No se importó ningún registro exitosamente.\n\n" +
                                      $"Fallidos: {fallidos}",
                                      "Importación Fallida",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Warning);

                        btnImportarDatos.IsEnabled = true;
                        btnSeleccionarArchivo.IsEnabled = true;
                        btnCancelar.IsEnabled = true;
                        OcultarBarraProgreso();
                    }
                }
                catch (Exception ex)
                {
                    this.Cursor = System.Windows.Input.Cursors.Arrow;
                    MessageBox.Show($"Error crítico durante la importación:\n\n{ex.Message}",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);

                    btnImportarDatos.IsEnabled = true;
                    btnSeleccionarArchivo.IsEnabled = true;
                    btnCancelar.IsEnabled = true;
                    OcultarBarraProgreso();
                }
            }
        }

        private string LimpiarDocumento(string documento)
        {
            if (string.IsNullOrWhiteSpace(documento))
                return "";

            string limpio = documento.Replace(".", "")
                                     .Replace(",", "")
                                     .Replace(" ", "")
                                     .Replace("-", "")
                                     .Replace("'", "")
                                     .Trim();

            return limpio;
        }

        private bool EsDocumentoValido(string documento)
        {
            if (string.IsNullOrWhiteSpace(documento))
                return false;

            return documento.All(char.IsDigit) && documento.Length >= 6 && documento.Length <= 11;
        }

        private void OcultarBarraProgreso()
        {
            progressBar.Visibility = Visibility.Collapsed;
            txtProgreso.Visibility = Visibility.Collapsed;
            borderProgreso.Visibility = Visibility.Collapsed;
            progressBar.Value = 0;
        }

        public System.Data.DataTable ObtenerDatosExcel()
        {
            return datosExcel;
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("¿Estás seguro que deseas cancelar?\n\nLos datos no se importarán.",
                                       "Confirmar",
                                       MessageBoxButton.YesNo,
                                       MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.DialogResult = false;
                this.Close();
            }
        }

        private void LimpiarDatos()
        {
            datosExcel = null;
            dgVistaPrevia.ItemsSource = null;
            txtArchivoSeleccionado.Text = "Ningún archivo seleccionado";
            txtTotalRegistros.Text = "0 registros cargados";
            btnImportarDatos.IsEnabled = false;
            OcultarBarraProgreso();
        }
    }
}