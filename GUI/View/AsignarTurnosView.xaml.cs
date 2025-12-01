using System;
using System.Linq;
using System.Windows;
using BLL;
using ENTITY; 

namespace GUI.View
{
    public partial class AsignarTurnosView : Window
    {
        private readonly ReservaService _reservaService;

        public bool TurnosAsignados { get; private set; }

        public AsignarTurnosView()
        {
            InitializeComponent();
            _reservaService = new ReservaService();
            TurnosAsignados = false;
        }

        public AsignarTurnosView(ReservaService reservaService)
        {
            InitializeComponent();
            _reservaService = reservaService ?? throw new ArgumentNullException(nameof(reservaService));
            TurnosAsignados = false;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            dpFechaAsignacion.SelectedDate = DateTime.Today;
        }

        private void BtnAsignar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!dpFechaAsignacion.SelectedDate.HasValue)
                {
                    MostrarAdvertencia("Fecha Requerida", "Debes seleccionar una fecha.");
                    return;
                }

                DateTime fechaSeleccionada = dpFechaAsignacion.SelectedDate.Value.Date;

                // ✅ Obtener reservas pendientes para esa fecha
                var resultado = _reservaService.ObtenerPendientesPorFecha(fechaSeleccionada);

                if (!resultado.Exito)
                {
                    MostrarError("Error", resultado.Mensaje);
                    return;
                }

                if (resultado.DataList == null || resultado.DataList.Count == 0)
                {
                    MostrarInformacion("Sin Reservas",
                        $"No hay reservas pendientes para el {fechaSeleccionada:dd/MM/yyyy}");
                    return;
                }

                // Confirmar con el usuario
                var confirmResult = MessageBox.Show(
                    $"¿Asignar turnos automáticamente?\n\n" +
                    $"Fecha: {fechaSeleccionada:dd/MM/yyyy}\n" +
                    $"Total de reservas: {resultado.DataList.Count}\n" +
                    $"Turnos a asignar: 1 a {resultado.DataList.Count}",
                    "Confirmar Asignación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (confirmResult != MessageBoxResult.Yes)
                    return;

                this.Cursor = System.Windows.Input.Cursors.Wait;
                var resultadoAsignacion = _reservaService.AsignarTurnosPorFecha(fechaSeleccionada);

                this.Cursor = System.Windows.Input.Cursors.Arrow;

                if (resultadoAsignacion.Exito)
                {
                    MostrarExito("Éxito", resultadoAsignacion.Mensaje);

                    // Notificar al turnero
                    TurneroHub.NotificarActualizacionTurnero();

                    TurnosAsignados = true;
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MostrarError("Error", resultadoAsignacion.Mensaje);
                }
            }
            catch (Exception ex)
            {
                this.Cursor = System.Windows.Input.Cursors.Arrow;
                MostrarError("Error", $"Error al asignar turnos:\n\n{ex.Message}");
            }
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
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
    }
}