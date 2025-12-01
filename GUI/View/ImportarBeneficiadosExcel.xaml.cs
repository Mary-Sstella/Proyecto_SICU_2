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
    public partial class ImportarBeneficiadosExcel : System.Windows.Window
    {
        private System.Data.DataTable datosExcel;
        private AuxiliarBeneficiadosService auxiliarService;

        public bool DatosImportados { get; private set; }

        public ImportarBeneficiadosExcel()
        {
            InitializeComponent();
            auxiliarService = new AuxiliarBeneficiadosService();
            DatosImportados = false;

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }

        private void TxtLimiteInasistencias_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = !int.TryParse(e.Text, out _);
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
            if (datosExcel != null && datosExcel.Columns.Count >= 11)
            {
                // ✅ Nombres corregidos para coincidir con tu BD
                datosExcel.Columns[0].ColumnName = "Numero identificacion";
                datosExcel.Columns[1].ColumnName = "Tipo identificacion";
                datosExcel.Columns[2].ColumnName = "Nombre";
                datosExcel.Columns[3].ColumnName = "Apellidos";
                datosExcel.Columns[4].ColumnName = "Correo personal";
                datosExcel.Columns[5].ColumnName = "Correo institucional";
                datosExcel.Columns[6].ColumnName = "Lunes";
                datosExcel.Columns[7].ColumnName = "Martes";
                datosExcel.Columns[8].ColumnName = "Miercoles";
                datosExcel.Columns[9].ColumnName = "Jueves";
                datosExcel.Columns[10].ColumnName = "Viernes";

                dgVistaPrevia.ItemsSource = null;
                dgVistaPrevia.ItemsSource = datosExcel.DefaultView;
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
            if (!dpFechaInicio.SelectedDate.HasValue || !dpFechaFin.SelectedDate.HasValue)
            {
                MessageBox.Show("Debes seleccionar las fechas de inicio y fin del semestre.",
                              "Fechas Requeridas",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                return;
            }

            if (dpFechaInicio.SelectedDate >= dpFechaFin.SelectedDate)
            {
                MessageBox.Show("La fecha de inicio debe ser menor a la fecha de fin.",
                              "Fechas Inválidas",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLimiteInasistencias.Text))
            {
                MessageBox.Show("Debes ingresar el límite de inasistencias.\n\n" +
                              "Ejemplo: 3, 5, 7, etc.",
                              "Límite Requerido",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtLimiteInasistencias.Text, out int limiteInasistencias) || limiteInasistencias <= 0)
            {
                MessageBox.Show("El límite de inasistencias debe ser un número mayor a cero.",
                              "Límite Inválido",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                return;
            }

            if (limiteInasistencias > 20)
            {
                MessageBox.Show("El límite de inasistencias es muy alto. Valor máximo: 20",
                              "Límite Excesivo",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                return;
            }

            DateTime fechaInicio = dpFechaInicio.SelectedDate.Value;
            DateTime fechaFin = dpFechaFin.SelectedDate.Value;

            var result = MessageBox.Show(
                $"¿Estás seguro que deseas importar {datosExcel.Rows.Count} beneficiados a la base de datos?\n\n" +
                $"Período: {fechaInicio:dd/MM/yyyy} - {fechaFin:dd/MM/yyyy}\n" +
                $"Límite de inasistencias: {limiteInasistencias}\n\n" +
                "Los datos se procesarán completamente:\n" +
                "  • Inserción en AUXILIAR_BENEFICIADOS\n" +
                "  • Distribución a ESTUDIANTE y RESERVAS\n" +
                "  • Generación de fechas específicas",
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
                    string logPath = @"C:\temp\importacion_fase1.txt";
                    System.IO.Directory.CreateDirectory(@"C:\temp");
                    System.IO.File.WriteAllText(logPath, "=== FASE 1: IMPORTACIÓN A AUXILIAR_BENEFICIADOS ===\n\n");
                    System.IO.File.AppendAllText(logPath, $"Total de registros en Excel: {total}\n");
                    System.IO.File.AppendAllText(logPath, $"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n\n");

                    System.IO.File.AppendAllText(logPath, "Limpiando tabla auxiliar...\n");
                    auxiliarService.LimpiarTablaAuxiliar();
                    System.IO.File.AppendAllText(logPath, "Tabla auxiliar limpiada\n\n");
                    txtProgreso.Text = "Fase 1/2: Importando datos a tabla auxiliar...";

                    for (int i = 0; i < datosExcel.Rows.Count; i++)
                    {
                        DataRow row = datosExcel.Rows[i];

                        int progreso = i + 1;
                        progressBar.Value = (progreso * 50.0) / total;
                        txtProgreso.Text = $"Fase 1/2: Procesando {progreso} de {total} beneficiados...";
                        txtEstadoActual.Text = $"Exitosos: {exitosos}  |  Fallidos: {fallidos}";

                        await System.Windows.Threading.Dispatcher.Yield();

                        try
                        {
                            System.IO.File.AppendAllText(logPath, $"\n--------------------------------------\n");
                            System.IO.File.AppendAllText(logPath, $"FILA {i + 2} (índice {i})\n");
                            System.IO.File.AppendAllText(logPath, $"-----------------------------------------\n");

                            string documentoOriginal = row[0]?.ToString()?.Trim() ?? "";
                            System.IO.File.AppendAllText(logPath, $"Documento original: [{documentoOriginal}]\n");

                            string documentoLimpio = LimpiarDocumento(documentoOriginal);
                            System.IO.File.AppendAllText(logPath, $"Documento limpio: [{documentoLimpio}]\n");

                            AuxiliarBeneficiados beneficiado = new AuxiliarBeneficiados
                            {
                                NumeroIdentificacion = string.IsNullOrWhiteSpace(documentoLimpio) ? (long?)null : Convert.ToInt64(documentoLimpio),
                                TipoIdentificacion = row[1]?.ToString()?.Trim() ?? "CC",
                                Nombre = row[2]?.ToString()?.Trim() ?? "",
                                Apellidos = row[3]?.ToString()?.Trim() ?? "",
                                CorreoPersonal = row[4]?.ToString()?.Trim() ?? "",
                                CorreoInstitucional = row[5]?.ToString()?.Trim() ?? "",
                                Lunes = row[6]?.ToString()?.Trim() ?? "",
                                Martes = row[7]?.ToString()?.Trim() ?? "",
                                Miercoles = row[8]?.ToString()?.Trim() ?? "",
                                Jueves = row[9]?.ToString()?.Trim() ?? "",
                                Viernes = row[10]?.ToString()?.Trim() ?? ""
                            };

                            System.IO.File.AppendAllText(logPath, $"Tipo ID: [{beneficiado.TipoIdentificacion}]\n");
                            System.IO.File.AppendAllText(logPath, $"Nombre: [{beneficiado.Nombre}]\n");
                            System.IO.File.AppendAllText(logPath, $"Apellidos: [{beneficiado.Apellidos}]\n");
                            System.IO.File.AppendAllText(logPath, $"Correo Personal: [{beneficiado.CorreoPersonal}]\n");
                            System.IO.File.AppendAllText(logPath, $"Correo Institucional: [{beneficiado.CorreoInstitucional}]\n");

                            // Validaciones básicas
                            if (!beneficiado.NumeroIdentificacion.HasValue ||
                                string.IsNullOrWhiteSpace(beneficiado.Nombre) ||
                                string.IsNullOrWhiteSpace(beneficiado.Apellidos))
                            {
                                fallidos++;
                                string error = $"Fila {i + 2}: Datos incompletos";
                                errores.Add(error);
                                System.IO.File.AppendAllText(logPath, $"RECHAZADO: Datos incompletos\n");
                                System.IO.File.AppendAllText(logPath, $"   - Documento válido: {beneficiado.NumeroIdentificacion.HasValue}\n");
                                System.IO.File.AppendAllText(logPath, $"   - Nombre válido: {!string.IsNullOrWhiteSpace(beneficiado.Nombre)}\n");
                                System.IO.File.AppendAllText(logPath, $"   - Apellidos válido: {!string.IsNullOrWhiteSpace(beneficiado.Apellidos)}\n");
                                continue;
                            }

                            if (!EsDocumentoValido(documentoLimpio))
                            {
                                fallidos++;
                                string error = $"Fila {i + 2}: Documento inválido '{documentoOriginal}'";
                                errores.Add(error);
                                System.IO.File.AppendAllText(logPath, $"RECHAZADO: Documento inválido\n");
                                continue;
                            }

                            if (!string.IsNullOrWhiteSpace(beneficiado.CorreoPersonal) &&
                                !auxiliarService.ValidarCorreoElectronico(beneficiado.CorreoPersonal))
                            {
                                fallidos++;
                                string error = $"Fila {i + 2}: Correo personal inválido";
                                errores.Add(error);
                                System.IO.File.AppendAllText(logPath, $"RECHAZADO: Correo personal inválido\n");
                                continue;
                            }

                            System.IO.File.AppendAllText(logPath, "Validaciones OK, insertando en BD...\n");
                            var resultado = await auxiliarService.InsertarAsync(beneficiado);

                            if (resultado.Exito)
                            {
                                exitosos++;
                                System.IO.File.AppendAllText(logPath, $"INSERTADO EXITOSAMENTE\n");
                            }
                            else
                            {
                                fallidos++;
                                string error = $"Fila {i + 2}: {resultado.Mensaje}";
                                errores.Add(error);
                                System.IO.File.AppendAllText(logPath, $"ERROR BD: {resultado.Mensaje}\n");
                            }
                        }
                        catch (Exception ex)
                        {
                            fallidos++;
                            string error = $"Fila {i + 2}: {ex.Message}";
                            errores.Add(error);
                            System.IO.File.AppendAllText(logPath, $" EXCEPCIÓN: {ex.Message}\n");
                            System.IO.File.AppendAllText(logPath, $"   StackTrace: {ex.StackTrace}\n");
                        }
                    }

                    System.IO.File.AppendAllText(logPath, $"\n----------------------------------------\n");
                    System.IO.File.AppendAllText(logPath, $"RESUMEN FASE 1\n");
                    System.IO.File.AppendAllText(logPath, $"------------------------------------------\n");
                    System.IO.File.AppendAllText(logPath, $"Total procesados: {total}\n");
                    System.IO.File.AppendAllText(logPath, $"Exitosos: {exitosos}\n");
                    System.IO.File.AppendAllText(logPath, $"Fallidos: {fallidos}\n\n");
                    // FASE 2: PROCESAR Y GENERAR FECHAS

                    if (exitosos > 0)
                    {
                        progressBar.Value = 50;
                        txtProgreso.Text = "Fase 2/2: Distribuyendo datos y generando fechas del semestre...";
                        txtEstadoActual.Text = "Procesando en la base de datos...";

                        progressBar.IsIndeterminate = true;

                        await Task.Delay(500);

                        try
                        {
                            System.IO.File.AppendAllText(logPath, "INICIANDO FASE 2: Llamando procedimiento almacenado...\n");
                            System.IO.File.AppendAllText(logPath, $"Parámetros:\n");
                            System.IO.File.AppendAllText(logPath, $"  - Fecha Inicio: {fechaInicio:dd/MM/yyyy}\n");
                            System.IO.File.AppendAllText(logPath, $"  - Fecha Fin: {fechaFin:dd/MM/yyyy}\n");
                            System.IO.File.AppendAllText(logPath, $"  - Límite Inasistencias: {limiteInasistencias}\n\n");

                            var resultadoProceso = await auxiliarService.ProcesarBeneficiadosCompletoAsync(
                                fechaInicio,
                                fechaFin,
                                limiteInasistencias);

                            System.IO.File.AppendAllText(logPath, $"Resultado procedimiento:\n");
                            System.IO.File.AppendAllText(logPath, $"Éxito: {resultadoProceso.Exito}\n");
                            System.IO.File.AppendAllText(logPath, $"Mensaje: {resultadoProceso.Mensaje}\n");

                            progressBar.IsIndeterminate = false;
                            progressBar.Value = 100;
                            txtProgreso.Text = "Proceso completado exitosamente";

                            await Task.Delay(500);

                            this.Cursor = System.Windows.Input.Cursors.Arrow;

                            if (resultadoProceso.Exito)
                            {
                                string mensajeFinal = $"-----------------------------------\n" +
                                                    $"   IMPORTACIÓN COMPLETA\n" +
                                                    $"--------------------------------------\n\n" +
                                                    $"FASE 1 - Importación Excel:\n" +
                                                    $"Exitosos: {exitosos}\n" +
                                                    $"Fallidos: {fallidos}\n" +
                                                    $" Total: {total}\n\n" +
                                                    $"FASE 2 - Procesamiento:\n" +
                                                    resultadoProceso.Mensaje.Replace("Proceso completado exitosamente:\n\n", "") + "\n\n" +
                                                    $"Período: {fechaInicio:dd/MM/yyyy} - {fechaFin:dd/MM/yyyy}\n" +
                                                    $"Límite de inasistencias: {limiteInasistencias} por estudiante\n\n" +
                                                    $"Log detallado guardado en:\n{logPath}";

                                if (errores.Count > 0 && errores.Count <= 5)
                                {
                                    mensajeFinal += $"\n\n⚠ Errores encontrados:\n";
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
                                MessageBox.Show($"❌ Error en la Fase 2:\n\n{resultadoProceso.Mensaje}\n\n" +
                                              "Los datos se importaron a AUXILIAR_BENEFICIADOS pero no se procesaron completamente.\n\n" +
                                              $"evisa el log en:\n{logPath}",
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

                            System.IO.File.AppendAllText(logPath, $"\nEXCEPCIÓN EN FASE 2:\n");
                            System.IO.File.AppendAllText(logPath, $"Mensaje: {exProceso.Message}\n");
                            System.IO.File.AppendAllText(logPath, $"StackTrace: {exProceso.StackTrace}\n");

                            MessageBox.Show($"Error al procesar los datos:\n\n{exProceso.Message}\n\n" +
                                          "Los datos se importaron a AUXILIAR_BENEFICIADOS pero el procesamiento falló.\n\n" +
                                          $"Revisa el log en:\n{logPath}",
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
                                      $"Fallidos: {fallidos}\n\n" +
                                      $"📋 Revisa el log detallado en:\n{logPath}",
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