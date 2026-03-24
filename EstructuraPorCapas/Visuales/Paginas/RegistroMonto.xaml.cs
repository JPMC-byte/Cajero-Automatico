using System.Windows;
using System.Windows.Controls;
using CajeroAutomatico.EstructuraPorCapas.Logica;
using CajeroAutomatico.Modelos.Entidades;

namespace CajeroAutomatico.EstructuraPorCapas.Visuales.Paginas
{
    public partial class RegistroMonto : Page
    {
        private readonly TipoRetiro _tipoRetiro;
        private readonly string _numeroIngresado;
        private int _montoSeleccionado = 0;
        private Button _botonActivo = null;

        private MainWindow VentanaPrincipal =>
        (MainWindow)Window.GetWindow(this);

        public RegistroMonto(TipoRetiro tipoRetiro, string numeroIngresado)
        {
            InitializeComponent();
            _tipoRetiro      = tipoRetiro;
            _numeroIngresado = numeroIngresado;

            switch (_tipoRetiro)
            {
                case TipoRetiro.Nequi:
                    txtTipoRetiro.Text = "RETIRO NEQUI"; break;
                case TipoRetiro.AhorroALaMano:
                    txtTipoRetiro.Text = "RETIRO AHORRO A LA MANO"; break;
                case TipoRetiro.CuentaAhorros:
                    txtTipoRetiro.Text = "RETIRO CUENTA DE AHORROS"; break;
            }
        }

        private void BtnMonto_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;

            if (_botonActivo != null)
                _botonActivo.Style = (Style)FindResource("EstiloBotonMonto");

            btn.Style = (Style)FindResource("EstiloBotonMontoSeleccionado");
            _botonActivo = btn;

            _montoSeleccionado = int.Parse(btn.Tag.ToString());
            btnContinuar.IsEnabled = true;
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            VentanaPrincipal.NavegarAClave(_tipoRetiro, _numeroIngresado);
        }

        private void btnPersonalizado_Click(object sender, RoutedEventArgs e)
        {
            VentanaPrincipal.NavegarAMontoPersonalizado(_tipoRetiro, _numeroIngresado);
        }

        private void btnContinuar_Click(object sender, RoutedEventArgs e)
        {
            VentanaPrincipal.NavegarAResultado(_tipoRetiro, _numeroIngresado, _montoSeleccionado);
        }
    }
}