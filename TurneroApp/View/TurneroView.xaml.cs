using BLL;
using DAL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace TurneroApp.View
{
    public partial class TurneroView : Window
    {
        private DispatcherTimer timer;
        private DispatcherTimer timerActualizacion;
        private ReservaService reservaService;
        private EstudianteService estudianteService;

        public TurneroView()
        {
            InitializeComponent();
            reservaService = new ReservaService();
            estudianteService = new EstudianteService();

            InicializarTimer();
            ActualizarFechaHora();

            TurneroHub.TurneroActualizado += TurneroHub_TurneroActualizado;

            timerActualizacion = new DispatcherTimer();
            timerActualizacion.Interval = TimeSpan.FromSeconds(3);
            timerActualizacion.Tick += (s, e) => CargarProximosTurnos();
            timerActualizacion.Start();

            // Cargar turnos iniciales
            CargarProximosTurnos();
        }

        private void TurneroHub_TurneroActualizado(object sender, EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                System.Diagnostics.Debug.WriteLine($"Actualización recibida: {DateTime.Now:HH:mm:ss}");
                CargarProximosTurnos();
            });
        }

        private void InicializarTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            ActualizarFechaHora();
        }

        private void ActualizarFechaHora()
        {
            DateTime ahora = DateTime.Now;
            txtFecha.Text = ahora.ToString("dd / MMMM / yyyy");
            txtHora.Text = ahora.ToString("HH:mm:ss");
        }

        public void CargarProximosTurnos()
        {
            try
            {
                var detalleRepository = new DetalleReservaRepository();
                var resultado = detalleRepository.ObtenerPorFecha(DateTime.Today);

                if (!resultado.Exito || resultado.DataList == null)
                {
                    LimpiarTurnos();
                    return;
                }

                var reservasHoy = resultado.DataList
                    .Where(d => d.Estado?.ToUpper() == "PENDIENTE" && d.NumeroTurno.HasValue)
                    .OrderBy(d => d.NumeroTurno)
                    .ToList();

                if (reservasHoy.Count == 0)
                {
                    LimpiarTurnos();
                    return;
                }

                // Turno actual
                var turnoActual = reservasHoy.First();
                ActualizarTurnoActual(
                    turnoActual.NumeroTurno.Value.ToString("D3"),
                    turnoActual.NombreEstudiante,
                    ""
                );

                // Siguientes turnos
                var siguientesTurnos = reservasHoy.Skip(1).Take(4).ToList();
                MostrarSiguientesTurnos(siguientesTurnos);
                txtTotalSiguientes.Text = $"{siguientesTurnos.Count} en espera";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error: {ex.Message}");
            }
        }

        private void MostrarSiguientesTurnos(List<DetalleReserva> turnos)
        {
            panelTurnosSiguientes.Children.Clear();

            string[] colores = new[]
            {
                "#EEF2FF|#6366F1",
                "#FEF3C7|#F59E0B",
                "#DBEAFE|#3B82F6",
                "#D1FAE5|#10B981"
            };

            for (int i = 0; i < turnos.Count; i++)
            {
                var detalle = turnos[i];
                string[] color = colores[i % colores.Length].Split('|');

                var turnoCard = CrearTarjetaTurno(
                    detalle.NumeroTurno.Value.ToString("D3"),
                    detalle.NombreEstudiante,
                    color[0],
                    color[1]
                );

                panelTurnosSiguientes.Children.Add(turnoCard);
            }
        }

        public void ActualizarTurnoActual(string numeroTurno, string nombreEstudiante, string carrera)
        {
            txtTurnoActual.Text = numeroTurno;
            txtEstudianteActual.Text = nombreEstudiante;
            txtCarreraActual.Text = carrera;
        }

        private Border CrearTarjetaTurno(string numeroTurno, string nombre, string colorFondo, string colorTexto)
        {
            var border = new Border
            {
                Style = (Style)FindResource("TurnoSiguienteCard"),
                Padding = new Thickness(20)
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var borderNumero = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorFondo)),
                CornerRadius = new CornerRadius(12),
                Width = 80,
                Height = 80,
                Padding = new Thickness(5)
            };
            Grid.SetColumn(borderNumero, 0);

            var stackNumero = new StackPanel { VerticalAlignment = VerticalAlignment.Center };

            var txtNumero = new TextBlock
            {
                Text = numeroTurno,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorTexto)),
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            stackNumero.Children.Add(txtNumero);

            var linea = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorTexto)),
                Height = 2,
                Margin = new Thickness(10, 5, 10, 5)
            };
            stackNumero.Children.Add(linea);

            borderNumero.Child = stackNumero;
            grid.Children.Add(borderNumero);
            var stackNombre = new StackPanel
            {
                Margin = new Thickness(15, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(stackNombre, 1);

            var txtNombre = new TextBlock
            {
                Text = nombre,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E293B")),
                FontSize = 16,
                FontWeight = FontWeights.SemiBold
            };
            stackNombre.Children.Add(txtNombre);

            grid.Children.Add(stackNombre);
            border.Child = grid;

            return border;
        }

        private void LimpiarTurnos()
        {
            txtTurnoActual.Text = "---";
            txtEstudianteActual.Text = "Sin turnos pendientes";
            txtCarreraActual.Text = "";
            panelTurnosSiguientes.Children.Clear();
            txtTotalSiguientes.Text = "0 en espera";
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            timer?.Stop();
            timerActualizacion?.Stop();

            TurneroHub.TurneroActualizado -= TurneroHub_TurneroActualizado;
        }
    }
}