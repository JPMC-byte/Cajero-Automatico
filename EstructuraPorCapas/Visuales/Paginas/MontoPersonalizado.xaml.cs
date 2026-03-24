using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CajeroAutomatico.EstructuraPorCapas.Logica;
using CajeroAutomatico.Modelos.Entidades;

namespace CajeroAutomatico.EstructuraPorCapas.Visuales.Paginas
{
    public partial class MontoPersonalizado : Page
    {
        private readonly TipoRetiro _tipoRetiro;
        private readonly string _numeroIngresado;
        private ObservableCollection<string> _requisitos = new();

        private MainWindow VentanaPrincipal =>
        (MainWindow)Window.GetWindow(this);

        public MontoPersonalizado(TipoRetiro tipoRetiro, string numeroIngresado)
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

            listaRequisitos.ItemsSource = _requisitos;
            ActualizarRequisitos();
        }

        private void ActualizarRequisitos()
        {
            _requisitos.Clear();
            int limiteMaximo = ServicioRetiro.MontoMaximoARetirar(_tipoRetiro);
            int valor = 0;
            bool tieneValor  = txtMonto.Text.Length > 0;
            bool soloDigitos = tieneValor && Validaciones.EsSoloDigitos(txtMonto.Text);
            bool parseable  = soloDigitos && int.TryParse(txtMonto.Text, out valor);
            bool esMultiplo = parseable && valor >= 10000 && valor % 10000 == 0;
            bool bajoLimite = parseable && valor <= limiteMaximo;

            _requisitos.Add(EvaluarRequisito("Solo dígitos numéricos",
                !tieneValor || soloDigitos));
            _requisitos.Add(EvaluarRequisito("Múltiplo de $10.000",
                !tieneValor || esMultiplo));
            _requisitos.Add(EvaluarRequisito($"Máximo ${limiteMaximo:N0}",
                !tieneValor || bajoLimite));

            btnContinuar.IsEnabled = esMultiplo && bajoLimite;
        }

        private string EvaluarRequisito(string descripcion, bool cumplido) =>
            cumplido ? $"✔  {descripcion}" : $"✘  {descripcion}";

        private void txtMonto_TextChanged(object sender, TextChangedEventArgs e) =>
            ActualizarRequisitos();

        private void txtMonto_PreviewTextInput(object sender, TextCompositionEventArgs e) =>
            e.Handled = !Validaciones.EsDigito(e.Text);

        private void txtMonto_KeyDown(object sender, KeyEventArgs e)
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
                    if (txtMonto.Text.Length > 0)
                        txtMonto.Text = txtMonto.Text[..^1];
                    break;
                case "clear":
                    txtMonto.Text = "";
                    break;
                default:
                    txtMonto.Text += tag;
                    break;
            }

            txtMonto.CaretIndex = txtMonto.Text.Length;
            txtMonto.Focus();
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            VentanaPrincipal.NavegarAMonto(_tipoRetiro, _numeroIngresado);
        }

        private void btnContinuar_Click(object sender, RoutedEventArgs e)
        {
            int monto = int.Parse(txtMonto.Text);
            VentanaPrincipal.NavegarAResultado(_tipoRetiro, _numeroIngresado, monto);
        }
    }
}