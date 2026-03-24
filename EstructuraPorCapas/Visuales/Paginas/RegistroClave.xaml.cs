using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using CajeroAutomatico.EstructuraPorCapas.Logica;
using CajeroAutomatico.Modelos.Entidades;

namespace CajeroAutomatico.EstructuraPorCapas.Visuales.Paginas
{
    public partial class RegistroClave : Page
    {
        private readonly TipoRetiro _tipoRetiro;
        private readonly string _numeroIngresado;
        private ClaveGenerada _claveActual;
        private DispatcherTimer _temporizador;
        private ObservableCollection<string> _requisitos = new();

        private MainWindow VentanaPrincipal =>
            (MainWindow)Window.GetWindow(this);

        public RegistroClave(TipoRetiro tipoRetiro, string numeroIngresado)
        {
            InitializeComponent();
            _tipoRetiro      = tipoRetiro;
            _numeroIngresado = numeroIngresado;
            _claveActual     = new ClaveGenerada("");
            _temporizador    = new DispatcherTimer();
            ConfigurarSegunTipo();
        }

        private void ConfigurarSegunTipo()
        {
            listaRequisitos.ItemsSource = _requisitos;

            switch (_tipoRetiro)
            {
                case TipoRetiro.Nequi:
                    txtTipoRetiro.Text  = "RETIRO NEQUI";
                    txtInstruccion.Text = "Ingrese el código de 6 dígitos generado";
                    pwdClave.Visibility           = Visibility.Collapsed;
                    txtClave.Visibility           = Visibility.Visible;
                    panelCodigoNequi.Visibility   = Visibility.Visible;
                    txtClave.MaxLength            = 6;
                    IniciarTemporizadorNequi();
                    break;

                case TipoRetiro.AhorroALaMano:
                    txtTipoRetiro.Text  = "RETIRO AHORRO A LA MANO";
                    txtInstruccion.Text = "Ingrese su clave de 4 dígitos";
                    pwdClave.MaxLength  = 4;
                    break;

                case TipoRetiro.CuentaAhorros:
                    txtTipoRetiro.Text  = "RETIRO CUENTA DE AHORROS";
                    txtInstruccion.Text = "Ingrese su clave de 4 dígitos";
                    pwdClave.MaxLength  = 4;
                    break;
            }

            ActualizarRequisitos();
        }

        private void IniciarTemporizadorNequi()
        {
            GenerarNuevoCodigo();

            _temporizador.Interval = TimeSpan.FromSeconds(1);
            _temporizador.Tick    += Temporizador_Tick;
            _temporizador.Start();
        }

        private void GenerarNuevoCodigo()
        {
            string nuevoCodigo = new Random().Next(100000, 999999).ToString();
            _claveActual       = new ClaveGenerada(nuevoCodigo);
            txtCodigoGenerado.Text = nuevoCodigo;
            txtClave.Text          = "";
            ActualizarRequisitos();
        }

        private void Temporizador_Tick(object sender, EventArgs e)
        {
            int restantes = _claveActual.SegundosRestantes();
            txtContador.Text = $"Código válido por {restantes} segundo(s)";

            if (restantes <= 0)
                GenerarNuevoCodigo();
        }

        private void ActualizarRequisitos()
        {
            _requisitos.Clear();
            int longitudEsperada = _tipoRetiro == TipoRetiro.Nequi ? 6 : 4;
            string claveActual   = ObtenerClaveIngresada();

            _requisitos.Add(EvaluarRequisito("Solo dígitos numéricos",
                claveActual.Length == 0 || Validaciones.CumpleSoloDigitos(claveActual)));
            _requisitos.Add(EvaluarRequisito($"Exactamente {longitudEsperada} dígitos",
                Validaciones.CumpleLongitud(claveActual, longitudEsperada)));

            btnContinuar.IsEnabled =
                Validaciones.ValidarClave(claveActual, _tipoRetiro, out _);
        }

        private string ObtenerClaveIngresada()
        {
            return _tipoRetiro == TipoRetiro.Nequi
                ? txtClave.Text
                : pwdClave.Password;
        }

        private string EvaluarRequisito(string descripcion, bool cumplido) =>
            cumplido ? $"✔  {descripcion}" : $"✘  {descripcion}";

        private void txtClave_TextChanged(object sender, TextChangedEventArgs e) =>
            ActualizarRequisitos();

        private void txtClave_PreviewTextInput(object sender, TextCompositionEventArgs e) =>
            e.Handled = !Validaciones.EsDigito(e.Text);

        private void txtClave_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space) e.Handled = true;
        }

        private void pwdClave_PasswordChanged(object sender, RoutedEventArgs e) =>
            ActualizarRequisitos();

        private void pwdClave_KeyDown(object sender, KeyEventArgs e)
        {
            bool esDigito = e.Key >= Key.D0 && e.Key <= Key.D9
                         || e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9;
            bool esControl = e.Key == Key.Back || e.Key == Key.Delete
                          || e.Key == Key.Tab;
            if (!esDigito && !esControl)
                e.Handled = true;
        }

        private void BtnTeclado_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;
            string tag = btn.Tag?.ToString() ?? "";

            if (_tipoRetiro == TipoRetiro.Nequi)
            {
                switch (tag)
                {
                    case "back":
                        if (txtClave.Text.Length > 0)
                            txtClave.Text = txtClave.Text[..^1];
                        break;
                    case "clear":
                        txtClave.Text = "";
                        break;
                    default:
                        if (txtClave.Text.Length < txtClave.MaxLength)
                            txtClave.Text += tag;
                        break;
                }
                txtClave.CaretIndex = txtClave.Text.Length;
                txtClave.Focus();
            }
            else
            {
                switch (tag)
                {
                    case "back":
                        if (pwdClave.Password.Length > 0)
                            pwdClave.Password = pwdClave.Password[..^1];
                        break;
                    case "clear":
                        pwdClave.Password = "";
                        break;
                    default:
                        if (pwdClave.Password.Length < pwdClave.MaxLength)
                            pwdClave.Password += tag;
                        break;
                }
                pwdClave.Focus();
            }
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            _temporizador.Stop();
            VentanaPrincipal.NavegarARegistro(_tipoRetiro);
        }

        private void btnContinuar_Click(object sender, RoutedEventArgs e)
        {
            if (_tipoRetiro == TipoRetiro.Nequi)
            {
                if (!_claveActual.EstaVigente())
                {
                    MessageBox.Show(
                        "El código ingresado ya no está vigente.\nSe ha generado uno nuevo.",
                        "Código expirado",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    GenerarNuevoCodigo();
                    return;
                }

                if (txtClave.Text != _claveActual.Valor)
                {
                    MessageBox.Show(
                        "El código ingresado no coincide con el generado.",
                        "Código inválido",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }
            }

            _temporizador.Stop();
            VentanaPrincipal.NavegarAMonto(_tipoRetiro, _numeroIngresado);
        }

        private void btnMinimizar_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).WindowState = WindowState.Minimized;
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}