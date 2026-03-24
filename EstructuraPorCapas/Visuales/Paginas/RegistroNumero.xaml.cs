using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CajeroAutomatico.EstructuraPorCapas.Logica;
using CajeroAutomatico.Modelos.Entidades;

namespace CajeroAutomatico.EstructuraPorCapas.Visuales.Paginas
{
    public partial class RegistroNumero : Page
    {
        private readonly TipoRetiro _tipoRetiro;
        private ObservableCollection<string> _requisitos = new();

        private MainWindow VentanaPrincipal =>
            (MainWindow)Window.GetWindow(this);

        public RegistroNumero(TipoRetiro tipoRetiro)
        {
            InitializeComponent();
            _tipoRetiro = tipoRetiro;
            ConfigurarSegunTipo();
        }

        private void ConfigurarSegunTipo()
        {
            switch (_tipoRetiro)
            {
                case TipoRetiro.Nequi:
                    txtTipoRetiro.Text  = "RETIRO NEQUI";
                    txtInstruccion.Text = "Digite su número de celular (10 dígitos)";
                    txtNumero.MaxLength = 10;
                    break;
                case TipoRetiro.AhorroALaMano:
                    txtTipoRetiro.Text  = "RETIRO AHORRO A LA MANO";
                    txtInstruccion.Text = "Digite su número de cuenta (11 dígitos)";
                    txtNumero.MaxLength = 11;
                    break;
                case TipoRetiro.CuentaAhorros:
                    txtTipoRetiro.Text  = "RETIRO CUENTA DE AHORROS";
                    txtInstruccion.Text = "Digite su número de cuenta (11 dígitos)";
                    txtNumero.MaxLength = 11;
                    break;
            }

            listaRequisitos.ItemsSource = _requisitos;
            ActualizarRequisitos();
        }

        private void ActualizarRequisitos()
        {
            _requisitos.Clear();
            string num = txtNumero.Text;

            switch (_tipoRetiro)
            {
                case TipoRetiro.Nequi:
                    _requisitos.Add(EvaluarRequisito("Solo dígitos numéricos",
                        Validaciones.CumpleSoloDigitos(num)));
                    _requisitos.Add(EvaluarRequisito("Exactamente 10 dígitos",
                        Validaciones.CumpleLongitud(num, 10)));
                    break;
                case TipoRetiro.AhorroALaMano:
                    _requisitos.Add(EvaluarRequisito("Solo dígitos numéricos",
                        Validaciones.CumpleSoloDigitos(num)));
                    _requisitos.Add(EvaluarRequisito("Exactamente 11 dígitos",
                        Validaciones.CumpleLongitud(num, 11)));
                    _requisitos.Add(EvaluarRequisito("Primer dígito: 0 o 1",
                        Validaciones.CumplePrimerDigito(num, '0', '1')));
                    _requisitos.Add(EvaluarRequisito("Segundo dígito: 3",
                        Validaciones.CumpleSegundoDigito(num, '3')));
                    break;
                case TipoRetiro.CuentaAhorros:
                    _requisitos.Add(EvaluarRequisito("Solo dígitos numéricos",
                        Validaciones.CumpleSoloDigitos(num)));
                    _requisitos.Add(EvaluarRequisito("Exactamente 11 dígitos",
                        Validaciones.CumpleLongitud(num, 11)));
                    break;
            }
            btnContinuar.IsEnabled = Validaciones.ValidarTipoRetiro(num, _tipoRetiro, out _);
        }

        private string EvaluarRequisito(string descripcion, bool cumplido) =>
            cumplido ? $"✔  {descripcion}" : $"✘  {descripcion}";

        private void txtNumero_TextChanged(object sender, TextChangedEventArgs e) =>
            ActualizarRequisitos();

        private void txtNumero_PreviewTextInput(object sender, TextCompositionEventArgs e) =>
            e.Handled = !Validaciones.EsDigito(e.Text);

        private void txtNumero_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space) e.Handled = true;
        }

        private void BtnTeclado_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;
            string tag = btn.Tag?.ToString() ?? "";

            switch (tag)
            {
                case "back":
                    if (txtNumero.Text.Length > 0)
                        txtNumero.Text = txtNumero.Text[..^1];
                    break;
                case "clear":
                    txtNumero.Text = "";
                    break;
                default:
                    if (txtNumero.Text.Length < txtNumero.MaxLength)
                        txtNumero.Text += tag;
                    break;
            }

            txtNumero.CaretIndex = txtNumero.Text.Length;
            txtNumero.Focus();
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            VentanaPrincipal?.NavegarAInicio();
        }

        private void btnContinuar_Click(object sender, RoutedEventArgs e)
        {
            VentanaPrincipal.NavegarAClave(_tipoRetiro, txtNumero.Text);
        }
    }
}