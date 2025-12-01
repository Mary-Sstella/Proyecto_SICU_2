using System;
using System.Windows;
using System.Windows.Input;
using GUI.View;

namespace GUI.View
{
    public partial class LoginView : Window
    {
        private const string ADMIN_USUARIO = "admin";
        private const string ADMIN_PASSWORD = "admin12345";
        public LoginView()
        {
            InitializeComponent();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void btnMinimizar_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Por favor ingresa tu usuario",
                    "Validación",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContraseña.Password))
            {
                MessageBox.Show("Por favor ingresa tu contraseña",
                    "Validación",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                txtContraseña.Focus();
                return;
            }
            string usuarioIngresado = txtUsuario.Text.Trim();
            string passwordIngresada = txtContraseña.Password;

            if (usuarioIngresado == ADMIN_USUARIO && passwordIngresada == ADMIN_PASSWORD)
            {
                AdminView adminView = new AdminView();
                adminView.Show();

                this.Close();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.\n\n" +
                    "Por favor verifica tus credenciales e intenta nuevamente.",
                    "Error de Autenticación",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                txtContraseña.Clear();
                txtUsuario.Focus();
            }
        }
    }
}