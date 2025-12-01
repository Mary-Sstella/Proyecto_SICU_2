using AForge.Video;
using AForge.Video.DirectShow;
using BLL; 
using ENTITY; 
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using ZXing;
using LiveCharts;
using LiveCharts.Wpf;
using System.Windows.Media;


namespace GUI.View
{
    public partial class AdminView : Window
    {
        // SERVICIOS
        private readonly AsistenciaService _asistenciaService;
        private readonly EstudianteService _estudianteService;
        private readonly ReservaService _reservaService;
        private readonly DetalleCompraService _detalleCompraService;
        private readonly EstadisticaService _estadisticaService;

        // COLECCIONES OBSERVABLES
        private ObservableCollection<Estudiante> estudiantes;
        private ObservableCollection<DetalleReserva> reservas; 
        private ObservableCollection<DetalleCompra> compras;
        // COMPONENTES DE CÁMARA Y QR
        private FilterInfoCollection dispositivosCaptura;
        private VideoCaptureDevice camaraActual;
        private DispatcherTimer timerQR;
        private System.Drawing.Bitmap frameActual;
        private DetalleReserva reservaEscaneada = null;

        // TIMER PRINCIPAL
        private DispatcherTimer timer;
        public AdminView()
        {
            InitializeComponent();

            _estudianteService = new EstudianteService();
            _reservaService = new ReservaService();
            _detalleCompraService = new DetalleCompraService();
            _asistenciaService = new AsistenciaService();
            _estadisticaService = new EstadisticaService();

            InicializarComponentes();
        }

        public AdminView(
            EstudianteService estudianteService,
            ReservaService reservaService,
            DetalleCompraService detalleCompraService)
        {
            InitializeComponent();

            _estudianteService = estudianteService ?? throw new ArgumentNullException(nameof(estudianteService));
            _reservaService = reservaService ?? throw new ArgumentNullException(nameof(reservaService));
            _detalleCompraService = detalleCompraService ?? throw new ArgumentNullException(nameof(detalleCompraService));

            InicializarComponentes();
        }

        private void InicializarComponentes()
        {
            estudiantes = new ObservableCollection<Estudiante>();
            reservas = new ObservableCollection<DetalleReserva>(); 
            compras = new ObservableCollection<DetalleCompra>();

            InicializarTimer();
            CargarDatos();
            ActualizarFechaHora();
        }

        private void InicializarTimer()
        {
            timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            ActualizarFechaHora();
        }

        private void ActualizarFechaHora()
        {
            txtFechaHora.Text = DateTime.Now.ToString("dd '/' MMMM '/' yyyy / HH:mm:ss");
        }

        private void CargarDatos()
        {
            CargarUltimasReservas();
            CargarMetricasDashboard();
        }

        // DASHBOARD - MÉTRICAS

        private void CargarMetricasDashboard()
        {
            try
            {
                var resultadoActivos = _estudianteService.ObtenerEstudiantesActivos();
                if (resultadoActivos.Exito && resultadoActivos.DataList != null)
                {
                    txtEstudiantesActivos.Text = resultadoActivos.DataList.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar métricas", ex.Message);
            }
        }

        private void CargarUltimasReservas()
        {
            try
            {
                var resultado = _reservaService.ObtenerPorFecha(DateTime.Today); 

                if (resultado.Exito && resultado.DataList != null && resultado.DataList.Count > 0)
                {
                    var reservasHoy = resultado.DataList
                        .OrderBy(r => r.NumeroTurno ?? int.MaxValue)
                        .ThenBy(r => r.IdDetalle)
                        .ToList();

                    dgUltimasReservas.ItemsSource = reservasHoy;
                    txtReservas.Text = reservasHoy.Count.ToString();
                }
                else
                {
                    dgUltimasReservas.ItemsSource = null;
                    txtReservas.Text = "0";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al cargar últimas reservas: {ex.Message}");
                dgUltimasReservas.ItemsSource = null;
                txtReservas.Text = "0";
            }
        }

        // NAVEGACIÓN DEL MENÚ

        private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        {
            MostrarPanel(panelDashboard);
            DetenerCamara();
            CargarMetricasDashboard();
        }

        private void BtnEstudiantes_Click(object sender, RoutedEventArgs e)
        {
            MostrarPanel(panelEstudiantes);
            DetenerCamara();
            CargarEstudiantes();
        }

        private void BtnReservas_Click(object sender, RoutedEventArgs e)
        {
            MostrarPanel(PanelReservas);
            DetenerCamara();
            CargarReservas();
        }

        private void BtnCompras_Click(object sender, RoutedEventArgs e)
        {
            MostrarPanel(PanelCompras);
            DetenerCamara();
            CargarCompras();
        }

        private void BtnDocumentos_Click(object sender, RoutedEventArgs e)
        {
            MostrarPanel(PanelDocumentos);
            DetenerCamara();
            CargarBeneficiados();
            CargarCarreras();
        }

        private void BtnLecturaQR_Click(object sender, RoutedEventArgs e)
        {
            MostrarPanel(PanelLecturaQR);
            InicializarCamaras();
        }

        private void BtnEstadisticas_Click(object sender, RoutedEventArgs e)
        {
            MostrarPanel(panelEstadisticas);
            DetenerCamara();
            CargarEstadisticas();
        }

        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "¿Estás seguro que deseas cerrar sesión?",
                "Confirmar",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                timer?.Stop();
                LoginView loginView = new LoginView();
                loginView.Show();
                this.Close();
            }
        }

        private void MostrarPanel(StackPanel panelActivo)
        {
            panelDashboard.Visibility = Visibility.Collapsed;
            panelEstudiantes.Visibility = Visibility.Collapsed;
            PanelReservas.Visibility = Visibility.Collapsed;
            PanelCompras.Visibility = Visibility.Collapsed;
            PanelDocumentos.Visibility = Visibility.Collapsed;
            PanelLecturaQR.Visibility = Visibility.Collapsed;
            panelEstadisticas.Visibility = Visibility.Collapsed;

            panelActivo.Visibility = Visibility.Visible;
        }
        // MÓDULO: ESTUDIANTES

        private async void CargarEstudiantes()
        {
            try
            {
                this.Cursor = Cursors.Wait;

                var resultado = await _estudianteService.ObtenerTodosAsync();

                if (resultado.Exito)
                {
                    estudiantes = resultado.DataList != null && resultado.DataList.Count > 0
                        ? new ObservableCollection<Estudiante>(resultado.DataList)
                        : new ObservableCollection<Estudiante>();

                    dgEstudiantes.ItemsSource = estudiantes;
                }
                else
                {
                    estudiantes = new ObservableCollection<Estudiante>();
                    dgEstudiantes.ItemsSource = estudiantes;

                    if (!resultado.Mensaje.Contains("ORA-00942"))
                    {
                        MostrarError("Error al cargar estudiantes", resultado.Mensaje);
                    }
                }
            }
            catch (Exception ex)
            {
                estudiantes = new ObservableCollection<Estudiante>();
                dgEstudiantes.ItemsSource = estudiantes;

                if (!ex.Message.Contains("ORA-00942"))
                {
                    MostrarError("Error inesperado al cargar estudiantes", ex.Message);
                }
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        private void txtBuscarEstudiante_GotFocus(object sender, RoutedEventArgs e)
        {
            txtPlaceholder.Visibility = Visibility.Collapsed;
        }

        private void txtBuscarEstudiante_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarEstudiante.Text))
            {
                txtPlaceholder.Visibility = Visibility.Visible;
            }
        }

        private void txtBuscarEstudiante_TextChanged(object sender, TextChangedEventArgs e)
        {
            txtPlaceholder.Visibility = string.IsNullOrWhiteSpace(txtBuscarEstudiante.Text)
                ? Visibility.Visible
                : Visibility.Collapsed;

            FiltrarEstudiantes();
        }

        private void FiltrarEstudiantes()
        {
            string textoBusqueda = txtBuscarEstudiante.Text.ToLower().Trim();

            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                dgEstudiantes.ItemsSource = estudiantes;
            }
            else
            {
                try
                {
                    var estudiantesFiltrados = estudiantes.Where(est =>
                        est.Nombres.ToLower().Contains(textoBusqueda) ||
                        est.Apellidos.ToLower().Contains(textoBusqueda) ||
                        est.NombreCompleto.ToLower().Contains(textoBusqueda) ||
                        est.DocumentoDisplay.Contains(textoBusqueda) ||
                        (est.CorreoPersonal != null && est.CorreoPersonal.ToLower().Contains(textoBusqueda)) ||
                        (est.CorreoInstitucional != null && est.CorreoInstitucional.ToLower().Contains(textoBusqueda))
                    ).ToList();

                    dgEstudiantes.ItemsSource = estudiantesFiltrados;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al filtrar: {ex.Message}");
                }
            }
        }
        // MÓDULO: RESERVAS
        private void CargarReservas()
        {
            try
            {
                this.Cursor = Cursors.Wait;

                var resultado = _reservaService.ObtenerTodos();

                if (resultado.Exito && resultado.DataList != null && resultado.DataList.Count > 0)
                {
                    reservas = new ObservableCollection<DetalleReserva>(resultado.DataList);
                    AplicarFiltrosReservas();
                }
                else
                {
                    reservas = new ObservableCollection<DetalleReserva>();
                    ActualizarVistaReservas();

                    if (!resultado.Exito)
                    {
                        MostrarError("Error al cargar reservas", resultado.Mensaje);
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error inesperado al cargar reservas", ex.Message);
                reservas = new ObservableCollection<DetalleReserva>();
                ActualizarVistaReservas();
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }
        private void BtnMarcarEntregado_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                if (button == null) return;

                long idDetalle = Convert.ToInt64(button.Tag);

                var confirmar = MessageBox.Show(
                    "¿Marcar esta reserva como entregada y registrar asistencia?",
                    "Confirmar Entrega",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (confirmar != MessageBoxResult.Yes) return;

                this.Cursor = Cursors.Wait;
                var resultado = _asistenciaService.MarcarAsistenciaYEntrega(idDetalle);

                this.Cursor = Cursors.Arrow;

                if (resultado.Exito)
                {
                    MostrarExito("Éxito", "Reserva entregada y asistencia registrada ✅");
                    TurneroHub.NotificarActualizacionTurnero();

                    CargarUltimasReservas();
                    CargarReservas();
                }
                else
                {
                    MostrarError("Error", resultado.Mensaje);
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                MostrarError("Error", ex.Message);
            }
        }

        private void AplicarFiltrosReservas()
        {
            if (dgTodasReservas == null || txtTotalReservas == null || reservas == null)
                return;
            IEnumerable<DetalleReserva> reservasFiltradas = reservas;
            string textoBusqueda = txtBuscarReserva?.Text?.ToLower().Trim();
            if (!string.IsNullOrWhiteSpace(textoBusqueda))
            {
                reservasFiltradas = reservasFiltradas.Where(r =>
                    r.IdDetalle.ToString().Contains(textoBusqueda) ||
                    r.NumeroIdentificacion.ToString().Contains(textoBusqueda) ||
                    (r.NombreEstudiante != null && r.NombreEstudiante.ToLower().Contains(textoBusqueda)) ||
                    (r.Estado != null && r.Estado.ToLower().Contains(textoBusqueda)) ||
                    (r.NumeroTurno.HasValue && r.NumeroTurno.Value.ToString().Contains(textoBusqueda))
                );
            }
            if (dpFechaReserva?.SelectedDate.HasValue == true)
            {
                DateTime fechaSeleccionada = dpFechaReserva.SelectedDate.Value.Date;
                reservasFiltradas = reservasFiltradas.Where(r => r.FechaComida.Date == fechaSeleccionada);
            }
            if (cmbEstadoReserva?.SelectedItem is ComboBoxItem itemSeleccionado)
            {
                string estadoSeleccionado = itemSeleccionado.Content?.ToString();

                if (!string.IsNullOrEmpty(estadoSeleccionado) && estadoSeleccionado != "Todos los estados")
                {
                    reservasFiltradas = reservasFiltradas.Where(r =>
                        !string.IsNullOrWhiteSpace(r.Estado) &&
                        r.Estado.Equals(estadoSeleccionado, StringComparison.OrdinalIgnoreCase)
                    );
                }
            }

            var listaFiltrada = reservasFiltradas.ToList();
            dgTodasReservas.ItemsSource = listaFiltrada;
            txtTotalReservas.Text = $"Total: {listaFiltrada.Count} reservas";
        }

        private void ActualizarVistaReservas()
        {
            if (dgTodasReservas != null)
                dgTodasReservas.ItemsSource = reservas;
            if (txtTotalReservas != null)
                txtTotalReservas.Text = $"Total: {reservas?.Count ?? 0} reservas";
        }

        private void TxtBuscarReserva_GotFocus(object sender, RoutedEventArgs e)
        {
            txtPlaceholderReserva.Visibility = Visibility.Collapsed;
        }

        private void TxtBuscarReserva_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarReserva.Text))
            {
                txtPlaceholderReserva.Visibility = Visibility.Visible;
            }
        }

        private void TxtBuscarReserva_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtPlaceholderReserva != null)
            {
                txtPlaceholderReserva.Visibility = string.IsNullOrWhiteSpace(txtBuscarReserva.Text)
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }

            AplicarFiltrosReservas();
        }

        private void DpFechaReserva_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            AplicarFiltrosReservas();
        }

        private void CmbEstadoReserva_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AplicarFiltrosReservas();
        }

        private void BtnLimpiarFiltrosReservas_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFiltrosReservas();
            MostrarInformacion("Información", "Filtros limpiados correctamente.");
        }

        private void LimpiarFiltrosReservas()
        {
            if (txtBuscarReserva != null)
                txtBuscarReserva.Text = string.Empty;

            if (dpFechaReserva != null)
                dpFechaReserva.SelectedDate = null;

            if (cmbEstadoReserva != null)
                cmbEstadoReserva.SelectedIndex = 0;

            AplicarFiltrosReservas();
        }

        private void BtnAsignarTurnos_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                AsignarTurnosView asignarView = new AsignarTurnosView(_reservaService);
                bool? resultado = asignarView.ShowDialog();
                if (resultado == true && asignarView.TurnosAsignados)
                {
                    CargarUltimasReservas();
                    if (PanelReservas.Visibility == Visibility.Visible)
                    {
                        CargarReservas();
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error al abrir ventana de turnos", ex.Message);
            }
        }
        // MÓDULO: COMPRAS (CARTERA)
        private void CargarCompras()
        {
            try
            {
                this.Cursor = Cursors.Wait;
                var resultado = _detalleCompraService.ObtenerTodos();

                if (resultado.Exito && resultado.DataList != null && resultado.DataList.Count > 0)
                {
                    compras = new ObservableCollection<DetalleCompra>(resultado.DataList);
                    AplicarFiltrosCompras();
                    CargarMetricasCompras();
                }
                else
                {
                    compras = new ObservableCollection<DetalleCompra>();
                    ActualizarVistaCompras();
                    CargarMetricasCompras();

                    if (!resultado.Exito)
                    {
                        MostrarError("Error al cargar facturas", resultado.Mensaje);
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error inesperado al cargar facturas", ex.Message);
                compras = new ObservableCollection<DetalleCompra>();
                ActualizarVistaCompras();
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }
        private void AplicarFiltrosCompras()
        {
            if (dgTodasCompras == null || txtTotalCompras == null || compras == null)
            {
                return;
            }
            IEnumerable<DetalleCompra> comprasFiltradas = compras;
            string textoBusqueda = txtBuscarCompra?.Text?.ToLower().Trim();
            if (!string.IsNullOrWhiteSpace(textoBusqueda))
            {
                comprasFiltradas = comprasFiltradas.Where(c =>
                    c.CodigoCompra.ToString().Contains(textoBusqueda) ||
                    (c.NombreEstudiante != null && c.NombreEstudiante.ToLower().Contains(textoBusqueda)) ||
                    (c.DocumentoEstudiante != null && c.DocumentoEstudiante.Contains(textoBusqueda)) ||
                    (c.EstadoFactura != null && c.EstadoFactura.ToLower().Contains(textoBusqueda))
                );
            }
            if (dpFechaCompra?.SelectedDate.HasValue == true)
            {
                DateTime fechaSeleccionada = dpFechaCompra.SelectedDate.Value.Date;
                comprasFiltradas = comprasFiltradas.Where(c => c.FechaCompra.Date == fechaSeleccionada);
            }
            if (cmbEstadoFactura?.SelectedItem is ComboBoxItem itemSeleccionado)
            {
                string estadoSeleccionado = itemSeleccionado.Content?.ToString();

                if (!string.IsNullOrEmpty(estadoSeleccionado) && estadoSeleccionado != "Todos los estados")
                {
                    comprasFiltradas = comprasFiltradas.Where(c =>
                        !string.IsNullOrWhiteSpace(c.EstadoFactura) &&
                        c.EstadoFactura.Equals(estadoSeleccionado, StringComparison.OrdinalIgnoreCase)
                    );
                }
            }

            var listaFiltrada = comprasFiltradas.ToList();
            dgTodasCompras.ItemsSource = listaFiltrada;
            txtTotalCompras.Text = $"Total: {listaFiltrada.Count} facturas";
        }

        private void ActualizarVistaCompras()
        {
            if (dgTodasCompras != null)
                dgTodasCompras.ItemsSource = compras;
            if (txtTotalCompras != null)
                txtTotalCompras.Text = $"Total: {compras?.Count ?? 0} facturas";
        }

        private void CargarMetricasCompras()
        {
            try
            {
                if (compras == null || compras.Count == 0)
                {
                    txtTotalComprasMetrica.Text = "0";
                    txtComprasPagadas.Text = "0";
                    txtComprasPendientes.Text = "0";
                    return;
                }

                txtTotalComprasMetrica.Text = compras.Count.ToString();
                txtComprasPagadas.Text = compras.Count(c => c.EsPagada).ToString();
                txtComprasPendientes.Text = compras.Count(c => c.EsPendiente).ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar métricas de compras: {ex.Message}");
                txtTotalComprasMetrica.Text = "0";
                txtComprasPagadas.Text = "0";
                txtComprasPendientes.Text = "0";
            }
        }

        private void BtnAgregarFactura_Click(object sender, RoutedEventArgs e)
        {
            MostrarInformacion("Agregar Nueva Factura",
                "Funcionalidad para agregar nueva factura.\n\n" +
                "Aquí puedes crear una ventana de diálogo (AgregarFacturaView) " +
                "para permitir al administrador crear una nueva factura/compra.");
        }

        private void BtnVerDetalleCompra_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn == null) return;

                var compra = btn.DataContext as DetalleCompra;
                if (compra == null)
                {
                    MostrarAdvertencia("Error", "No se pudo obtener la factura seleccionada.");
                    return;
                }

                this.Cursor = Cursors.Wait;

                int idCartera = Convert.ToInt32(compra.CodigoCompra);
                var comprobanteService = new ComprobanteService();
                var resultado = comprobanteService.ObtenerPorIdCartera(idCartera);

                this.Cursor = Cursors.Arrow;

                if (resultado.Exito && resultado.Data != null && !string.IsNullOrEmpty(resultado.Data.UrlComprobante))
                {
                    try
                    {
                        VisorComprobanteView visor = new VisorComprobanteView(
                            resultado.Data.UrlComprobante,
                            resultado.Data.NombreArchivo ?? $"Comprobante_{compra.CodigoCompra}",
                            resultado.Data.TipoArchivo ?? "application/pdf"
                        );
                        visor.ShowDialog();
                        return;
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al abrir el comprobante", ex.Message);
                    }
                }

                // Mostrar detalle tradicional
                string detalle = GenerarDetalleFactura(compra, resultado);
                MessageBox.Show(detalle, "Detalle de Factura", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                MostrarError("Error al ver detalle", ex.Message);
            }
        }

        private string GenerarDetalleFactura(DetalleCompra compra, Response<Comprobante> resultadoComprobante)
        {
            string detalle = $"---------------------------------\n" +
                           $"   DETALLE DE FACTURA\n" +
                           $"------------------------------------\n\n" +
                           $"Código: {compra.CodigoCompra}\n" +
                           $"Estudiante: {compra.NombreEstudiante}\n" +
                           $"Documento: {compra.DocumentoEstudiante}\n" +
                           $"Fecha: {compra.FechaCompraFormateada}\n\n" +
                           $"-------------------------------------\n" +
                           $"DETALLE DE COMPRA\n" +
                           $"-------------------------------------\n\n" +
                           $"Cantidad: {compra.CantidadAlmuerzo} almuerzo(s)\n" +
                           $"Precio Unitario: {compra.PrecioUnitarioFormateado}\n" +
                           $"Monto Total: {compra.MontoTotalFormateado}\n\n" +
                           $"-------------------------------------\n" +
                           $"ESTADO\n" +
                           $"-------------------------------------\n\n" +
                           $"Estado: {compra.EstadoFacturaDisplay}\n\n";

            if (!resultadoComprobante.Exito || resultadoComprobante.Data == null)
            {
                detalle += "------------------------------------\n" +
                          "COMPROBANTE\n" +
                          "-------------------------------------\n\n" +
                          "No se encontró comprobante adjunto\n\n";
            }
            else if (string.IsNullOrEmpty(resultadoComprobante.Data.UrlComprobante))
            {
                detalle += "------------------------------------\n" +
                          "COMPROBANTE\n" +
                          "-------------------------------------\n\n" +
                          "El comprobante no tiene archivo asociado\n\n";
            }
            else
            {
                var comp = resultadoComprobante.Data;
                detalle += "-----------------------------------\n" +
                          "COMPROBANTE\n" +
                          "------------------------------------\n\n" +
                          $"Archivo encontrado\n" +
                          $"Nombre: {comp.NombreArchivo}\n" +
                          $"Tamaño: {comp.TamanoArchivoFormateado}\n" +
                          $"Fecha subida: {comp.FechaSubidaFormateada}\n" +
                          $"Estado: {comp.EstadoValidacion}\n\n";
            }

            detalle += "---------------------------------------------------\n\n" +
                      "Tip: Para adjuntar un comprobante, usa el botón\n" +
                      "'Agregar' en el módulo de Cartera y sube el PDF\n" +
                      "correspondiente.";

            return detalle;
        }

        private void BtnGenerarCartera_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_detalleCompraService == null)
                {
                    MostrarError("Error Interno", "El servicio de cartera no está inicializado.");
                    return;
                }

                var result = MessageBox.Show(
                    "¿Estás seguro que deseas generar la cartera desde las reservas?\n\n" +
                    "Este proceso creará registros en CARTERA para cada fecha específica " +
                    "de las reservas pendientes.\n\n" +
                    "Características del proceso:\n" +
                    "  • Se generará UN registro por FECHA y ESTUDIANTE\n" +
                    "  • Los registros duplicados serán omitidos automáticamente\n" +
                    "  • Solo se procesarán reservas en estado PENDIENTE\n" +
                    "  • El proceso puede tardar unos minutos\n\n" +
                    "¿Deseas continuar?",
                    "Confirmar Generación de Cartera",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                    return;

                this.Cursor = Cursors.Wait;
                btnGenerarCartera.IsEnabled = false;

                var resultadoProceso = _detalleCompraService.GenerarCarteraDesdeReservas();

                this.Cursor = Cursors.Arrow;
                btnGenerarCartera.IsEnabled = true;

                if (resultadoProceso.Exito)
                {
                    MostrarExito("Generación Exitosa", resultadoProceso.Mensaje);

                    if (PanelCompras.Visibility == Visibility.Visible)
                    {
                        CargarCompras();
                    }
                }
                else
                {
                    MostrarError("Error", $"Error al generar la cartera:\n\n{resultadoProceso.Mensaje}");
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                btnGenerarCartera.IsEnabled = true;
                MostrarError("Error Crítico", $"Error inesperado al generar la cartera:\n\n{ex.Message}");
            }
        }

        private void TxtBuscarCompra_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtPlaceholderCompra != null)
                txtPlaceholderCompra.Visibility = Visibility.Collapsed;
        }

        private void TxtBuscarCompra_LostFocus(object sender, RoutedEventArgs e)
        {
            if (txtPlaceholderCompra != null && string.IsNullOrWhiteSpace(txtBuscarCompra?.Text))
            {
                txtPlaceholderCompra.Visibility = Visibility.Visible;
            }
        }

        private void TxtBuscarCompra_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtPlaceholderCompra != null)
            {
                txtPlaceholderCompra.Visibility = string.IsNullOrWhiteSpace(txtBuscarCompra?.Text)
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }

            AplicarFiltrosCompras();
        }

        private void DpFechaCompra_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            AplicarFiltrosCompras();
        }

        private void CmbEstadoFactura_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AplicarFiltrosCompras();
        }

        private void BtnLimpiarFiltrosCompras_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFiltrosCompras();
            MostrarInformacion("Información", "Filtros limpiados correctamente.");
        }

        private void LimpiarFiltrosCompras()
        {
            if (txtBuscarCompra != null)
                txtBuscarCompra.Text = string.Empty;

            if (dpFechaCompra != null)
                dpFechaCompra.SelectedDate = null;

            if (cmbEstadoFactura != null)
                cmbEstadoFactura.SelectedIndex = 0;

            AplicarFiltrosCompras();
        }

        private void BtnImportarBeneficiados_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ImportarBeneficiadosExcel importarView = new ImportarBeneficiadosExcel();
                bool? resultado = importarView.ShowDialog();

                if (resultado == true && importarView.DatosImportados)
                {
                    MostrarExito("Éxito", "Beneficiados importados exitosamente.");

                    CargarBeneficiados();
                    CargarEstudiantes(); 
                    CargarReservas(); 
                    CargarUltimasReservas(); 
                    CargarMetricasDashboard(); 
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error al importar beneficiados", ex.Message);
            }
        }

        private void BtnImportarCarreras_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ImportarCarrerasExcel importarView = new ImportarCarrerasExcel();
                bool? resultado = importarView.ShowDialog();

                if (resultado == true && importarView.DatosImportados)
                {
                    MostrarExito("Éxito", "Carreras importadas exitosamente.");
                    CargarCarreras();
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error al importar carreras", ex.Message);
            }
        }

        private async void CargarBeneficiados()
        {
            try
            {
                this.Cursor = Cursors.Wait;

                var auxiliarService = new AuxiliarBeneficiadosService();
                var resultado = await auxiliarService.ObtenerTodosAsync();

                if (resultado.Exito && resultado.DataList != null)
                {
                    dgBeneficiados.ItemsSource = resultado.DataList;
                    txtTotalBeneficiados.Text = $"Total: {resultado.DataList.Count} beneficiados";
                }
                else
                {
                    dgBeneficiados.ItemsSource = null;
                    txtTotalBeneficiados.Text = "Total: 0 beneficiados";
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar beneficiados", ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        private async void CargarCarreras()
        {
            try
            {
                this.Cursor = Cursors.Wait;

                var carreraService = new AuxiliarCarreraService();
                var resultado = await carreraService.ObtenerTodosAsync();

                if (resultado.Exito && resultado.DataList != null)
                {
                    dgCarreras.ItemsSource = resultado.DataList;
                    txtTotalCarreras.Text = $"Total: {resultado.DataList.Count} carreras";
                }
                else
                {
                    dgCarreras.ItemsSource = null;
                    txtTotalCarreras.Text = "Total: 0 carreras";
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar carreras", ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        private void InicializarCamaras()
        {
            try
            {
                timerQR = new DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(500)
                };
                timerQR.Tick += TimerQR_Tick;

                dispositivosCaptura = new FilterInfoCollection(FilterCategory.VideoInputDevice);

                if (dispositivosCaptura.Count == 0)
                {
                    MostrarAdvertencia("Sin Cámaras Disponibles",
                        "No se detectaron cámaras en el sistema.\n\n" +
                        "Por favor, conecta una cámara y vuelve a intentar.");
                    btnIniciarCamara.IsEnabled = false;
                    btnEscanearQR.IsEnabled = false;
                    return;
                }

                cmbCamaras.Items.Clear();
                foreach (FilterInfo device in dispositivosCaptura)
                {
                    cmbCamaras.Items.Add(device.Name);
                }

                cmbCamaras.SelectedIndex = 0;
                btnEscanearQR.IsEnabled = false;
            }
            catch (Exception ex)
            {
                MostrarError("Error al inicializar las cámaras", ex.Message);
            }
        }

        private void BtnIniciarCamara_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbCamaras.SelectedIndex == -1)
                {
                    MostrarAdvertencia("Cámara no seleccionada", "Por favor, selecciona una cámara primero.");
                    return;
                }

                if (camaraActual != null && camaraActual.IsRunning)
                {
                    MostrarInformacion("Información", "La cámara ya está en funcionamiento.");
                    return;
                }

                camaraActual = new VideoCaptureDevice(dispositivosCaptura[cmbCamaras.SelectedIndex].MonikerString);
                camaraActual.NewFrame += new NewFrameEventHandler(CamaraActual_NewFrame);
                camaraActual.Start();

                cameraPlaceholder.Visibility = Visibility.Collapsed;
                btnEscanearQR.IsEnabled = true;

                MostrarExito("Éxito",
                    "Cámara iniciada correctamente.\n\n" +
                    "Ahora puedes presionar 'Escanear QR' para comenzar a leer códigos.");
            }
            catch (Exception ex)
            {
                MostrarError("Error al iniciar la cámara", ex.Message);
            }
        }

        private void CamaraActual_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            frameActual = (System.Drawing.Bitmap)eventArgs.Frame.Clone();

            Dispatcher.Invoke(() =>
            {
                imgCamara.Source = ConvertirBitmapABitmapImage(frameActual);
            });
        }

        private BitmapImage ConvertirBitmapABitmapImage(System.Drawing.Bitmap bitmap)
        {
            using (MemoryStream memory = new MemoryStream())
            {
                bitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Bmp);
                memory.Position = 0;

                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memory;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();
                bitmapImage.Freeze();

                return bitmapImage;
            }
        }

        private void BtnEscanearQR_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (camaraActual == null || !camaraActual.IsRunning)
                {
                    MostrarAdvertencia("Cámara no activa",
                        "Primero debes iniciar la cámara.\n\n" +
                        "Presiona 'Iniciar Cámara' para comenzar.");
                    return;
                }

                txtResultadoQR.Text = string.Empty;
                timerQR.Start();

                MostrarInformacion("Escaneando",
                    "Escaneo iniciado.\n\n" +
                    "Posiciona el código QR frente a la cámara.\n" +
                    "El resultado aparecerá automáticamente.");
            }
            catch (Exception ex)
            {
                MostrarError("Error al iniciar el escaneo", ex.Message);
            }
        }

        private void TimerQR_Tick(object sender, EventArgs e)
        {
            if (frameActual == null)
                return;

            try
            {
                BarcodeReader reader = new BarcodeReader();
                var result = reader.Decode(frameActual);

                if (result != null)
                {
                    timerQR.Stop();
                    txtResultadoQR.Text = result.Text;

                    string numeroDocumento = ExtraerNumeroDocumento(result.Text);

                    if (!string.IsNullOrEmpty(numeroDocumento))
                    {
                        BuscarReservaPorDocumento(numeroDocumento);
                    }
                    else
                    {
                        MostrarAdvertencia("Error de Lectura",
                            $"No se pudo extraer el número de documento del QR.\n\nContenido: {result.Text}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al decodificar: {ex.Message}");
            }
        }

        private string ExtraerNumeroDocumento(string contenidoQR)
        {
            try
            {
                string[] partes = contenidoQR.Split('|');

                if (partes.Length >= 3)
                {
                    string numeroDocumento = partes[2].Trim();

                    if (System.Text.RegularExpressions.Regex.IsMatch(numeroDocumento, @"^\d+$"))
                    {
                        return numeroDocumento;
                    }
                }

                var match = System.Text.RegularExpressions.Regex.Match(contenidoQR, @"\b\d{6,11}\b");
                if (match.Success)
                {
                    return match.Value;
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al extraer documento: {ex.Message}");
                return null;
            }
        }

        private void BuscarReservaPorDocumento(string numeroDocumento)
        {
            try
            {
                this.Cursor = Cursors.Wait;

                if (!long.TryParse(numeroDocumento, out long documento))
                {
                    MostrarError("Error", "El número de documento no es válido.");
                    this.Cursor = Cursors.Arrow;
                    return;
                }

                var resultado = _reservaService.ObtenerPorEstudiante(documento);

                if (!resultado.Exito || resultado.DataList == null || resultado.DataList.Count == 0)
                {
                    MostrarAdvertencia("Sin reservas",
                        $"No se encontraron reservas para el documento: {numeroDocumento}");
                    this.Cursor = Cursors.Arrow;
                    return;
                }

                // Buscar reserva de HOY con turno asignado
                var reservaHoy = resultado.DataList
                    .Where(d => d.Estado?.ToUpper() == "PENDIENTE" &&
                               d.FechaComida.Date == DateTime.Today &&
                               d.NumeroTurno.HasValue)
                    .OrderBy(d => d.NumeroTurno)
                    .FirstOrDefault();

                if (reservaHoy == null)
                {
                    MostrarInformacion("Sin reservas para hoy",
                        "No hay reservas pendientes para hoy con turno asignado.");
                    this.Cursor = Cursors.Arrow;
                    return;
                }

                reservaEscaneada = reservaHoy;
                btnConfirmarEntrega.IsEnabled = true;

                MostrarExito("Reserva Encontrada",
                    $"Reserva encontrada:\n\n" +
                    $"Estudiante: {reservaHoy.NombreEstudiante}\n" +
                    $"Documento: {numeroDocumento}\n" +
                    $"Turno: {reservaHoy.NumeroTurno}\n" +
                    $"Fecha: {reservaHoy.FechaComidaFormateada}\n\n" +
                    "Presiona 'Confirmar Entrega' para marcar como entregado.");

                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                MostrarError("Error al buscar reserva", ex.Message);
            }
        }

        private void BtnConfirmarEntrega_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (reservaEscaneada == null)
                {
                    MostrarAdvertencia("Error", "No hay ninguna reserva escaneada para confirmar.");
                    return;
                }

                var result = MessageBox.Show(
                    $"¿Confirmar la entrega del almuerzo y registrar asistencia?\n\n" +
                    $"Turno: {reservaEscaneada.NumeroTurno}\n" +
                    $"Estudiante: {reservaEscaneada.NombreEstudiante}\n\n" +
                    $"Se marcará como entregado y se registrará la asistencia.",
                    "Confirmar Entrega",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                    return;

                this.Cursor = Cursors.Wait;

                // USAR NUEVO SERVICIO
                var resultadoMarcar = _asistenciaService.MarcarAsistenciaYEntrega(reservaEscaneada.IdDetalle);

                if (!resultadoMarcar.Exito)
                {
                    MostrarError("Error al marcar como entregado", resultadoMarcar.Mensaje);
                    this.Cursor = Cursors.Arrow;
                    return;
                }

                TurneroHub.NotificarActualizacionTurnero();

                reservaEscaneada = null;
                txtResultadoQR.Text = string.Empty;
                btnConfirmarEntrega.IsEnabled = false;
                CargarUltimasReservas();

                MostrarExito("Éxito",
                    "Entrega confirmada y asistencia registrada exitosamente.\n\n" +
                    "La reserva ha sido marcada como entregada con asistencia.");

                if (PanelReservas.Visibility == Visibility.Visible)
                {
                    CargarReservas();
                }

                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                MostrarError("Error al confirmar entrega", ex.Message);
            }
        }

        private void BtnProcesarInasistencias_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = MessageBox.Show(
                    "PROCESAR INASISTENCIAS DEL DÍA\n\n" +
                    "Este proceso:\n" +
                    "1. Revisará todas las reservas del día\n" +
                    "2. Incrementará el contador de inasistencias\n" +
                    "3. Inactivará estudiantes que superen el límite\n\n" +
                    "¿Deseas continuar?",
                    "Confirmar Proceso",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    return;

                this.Cursor = Cursors.Wait;

                var resultado = _asistenciaService.ProcesarInasistenciasDia();

                this.Cursor = Cursors.Arrow;

                if (resultado.Exito)
                {
                    MostrarExito("Proceso Completado", resultado.Mensaje);

                    CargarEstudiantes();
                    CargarReservas();
                }
                else
                {
                    MostrarError("Error", resultado.Mensaje);
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                MostrarError("Error al procesar inasistencias", ex.Message);
            }
        }

        private void CargarEstadisticas()
        {
            try
            {
                this.Cursor = Cursors.Wait;

                // Cargar ambos gráficos
                CargarGraficoCarreras();
                CargarGraficoDias();
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar estadísticas", ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        private void CargarGraficoCarreras()
        {
            try
            {
                var resultado = _estadisticaService.ObtenerEstudiantesPorCarrera();

                if (!resultado.Exito || resultado.DataList == null || resultado.DataList.Count == 0)
                {
                    // Mostrar mensaje de "sin datos"
                    chartEstudiantesPorCarrera.Visibility = Visibility.Collapsed;
                    borderSinDatosCarreras.Visibility = Visibility.Visible;
                    txtTotalEstudiantesEstadistica.Text = "0 estudiantes";
                    return;
                }

                // Ocultar mensaje de "sin datos"
                chartEstudiantesPorCarrera.Visibility = Visibility.Visible;
                borderSinDatosCarreras.Visibility = Visibility.Collapsed;

                // Paleta de colores moderna
                var colores = new[]
                {
                    "#6366F1", // Indigo
                    "#EC4899", // Pink
                    "#10B981", // Green
                    "#F59E0B", // Amber
                    "#8B5CF6", // Purple  
                    "#3B82F6", // Blue
                    "#F97316", // Orange
                    "#06B6D4", // Cyan
                    "#EF4444", // Red
                    "#14B8A6", // Teal
                    "#A855F7", // Violet
                    "#F43F5E", // Rose
                    "#84CC16", // Lime
                    "#0EA5E9", // Sky
                    "#FB923C", // Orange Light
                    "#22D3EE", // Cyan Light
                    "#F87171", // Red Light
                    "#4ADE80", // Green Light
                    "#FACC15", // Yellow
                    "#C084FC"  // Purple Light
                };

                var series = new SeriesCollection();
                int colorIndex = 0;

                foreach (var carrera in resultado.DataList)
                {
                    series.Add(new PieSeries
                    {
                        Title = carrera.Programa,
                        Values = new ChartValues<int> { carrera.CantidadEstudiantes },
                        DataLabels = true,
                        LabelPoint = point => $"{carrera.PorcentajeDisplay}",
                        Fill = new SolidColorBrush(
                            (Color)ColorConverter.ConvertFromString(colores[colorIndex % colores.Length])
                        ),
                        FontSize = 13,
                        FontWeight = FontWeights.SemiBold
                    });

                    colorIndex++;
                }

                chartEstudiantesPorCarrera.Series = series;

                // Actualizar total
                int total = resultado.DataList.Sum(c => c.CantidadEstudiantes);
                txtTotalEstudiantesEstadistica.Text = $"{total} estudiante{(total != 1 ? "s" : "")}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al cargar gráfico de carreras: {ex.Message}");
                chartEstudiantesPorCarrera.Visibility = Visibility.Collapsed;
                borderSinDatosCarreras.Visibility = Visibility.Visible;
            }
        }

        private void CargarGraficoDias()
        {
            try
            {
                var resultado = _estadisticaService.ObtenerReservasPorDia();

                if (!resultado.Exito || resultado.DataList == null || resultado.DataList.Count == 0)
                {
                    // Mostrar mensaje de "sin datos"
                    chartReservasPorDia.Visibility = Visibility.Collapsed;
                    borderSinDatosDias.Visibility = Visibility.Visible;
                    txtTotalReservasEstadistica.Text = "0 reservas";
                    return;
                }

                // Ocultar mensaje de "sin datos"
                chartReservasPorDia.Visibility = Visibility.Visible;
                borderSinDatosDias.Visibility = Visibility.Collapsed;

                // Preparar datos para el gráfico de barras
                var valores = new ChartValues<int>();
                var etiquetas = new List<string>();

                foreach (var dia in resultado.DataList.OrderBy(d => d.Orden))
                {
                    valores.Add(dia.CantidadReservas);
                    etiquetas.Add(dia.DiaSemanaDisplay);
                }

                // Crear serie de barras
                var series = new SeriesCollection
        {
            new ColumnSeries
            {
                Title = "Reservas",
                Values = valores,
                Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#10B981")),
                DataLabels = true,
                LabelPoint = point => point.Y.ToString(),
                FontSize = 13,
                FontWeight = FontWeights.Bold,
                MaxColumnWidth = 60
            }
        };

                chartReservasPorDia.Series = series;
                chartReservasPorDia.AxisX[0].Labels = etiquetas;

                // Actualizar total
                int total = resultado.DataList.Sum(d => d.CantidadReservas);
                txtTotalReservasEstadistica.Text = $"{total} reserva{(total != 1 ? "s" : "")}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al cargar gráfico de días: {ex.Message}");
                chartReservasPorDia.Visibility = Visibility.Collapsed;
                borderSinDatosDias.Visibility = Visibility.Visible;
            }
        }

        private void BtnActualizarEstadisticas_Click(object sender, RoutedEventArgs e)
        {
            CargarEstadisticas();
            MostrarExito("Estadísticas actualizadas", "Los datos se han actualizado correctamente.");
        }


        private void DetenerCamara()
        {
            try
            {
                timerQR?.Stop();

                if (camaraActual != null && camaraActual.IsRunning)
                {
                    camaraActual.SignalToStop();
                    camaraActual.WaitForStop();
                    camaraActual = null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al detener cámara: {ex.Message}");
            }
        }

        private void MostrarError(string titulo, string mensaje)
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void MostrarAdvertencia(string titulo, string mensaje)
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void MostrarInformacion(string titulo, string mensaje)
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void MostrarExito(string titulo, string mensaje)
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            timer?.Stop();
            DetenerCamara();
        }
    }
}