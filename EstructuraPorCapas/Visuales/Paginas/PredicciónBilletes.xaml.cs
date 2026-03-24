using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using CajeroAutomatico.EstructuraPorCapas.Logica;
using CajeroAutomatico.Modelos.Entidades;

namespace CajeroAutomatico.EstructuraPorCapas.Visuales.Paginas
{
    public partial class PrediccionBilletes : Page
    {
        private readonly TipoRetiro _tipoRetiro;
        private readonly string _numeroIngresado;
        private readonly int _cantidadRetiros;

        private ServicioRetiro ServicioRetiro => new ServicioRetiro();

        private MainWindow VentanaPrincipal =>
            (MainWindow)Window.GetWindow(this);

        public PrediccionBilletes(TipoRetiro tipoRetiro, string numeroIngresado, int monto)
        {
            InitializeComponent();
            _tipoRetiro = tipoRetiro;
            _numeroIngresado = numeroIngresado;
            _cantidadRetiros = monto;

            this.Loaded += async (s, e) => await CargarPrediccionAsync();
        }

        private async Task CargarPrediccionAsync()
        {
            panelResultado.Visibility = Visibility.Collapsed;
            panelCargando.Visibility  = Visibility.Visible;

            await Task.Delay(1200);

            int montoMaximo = ServicioRetiro.MontoMaximoARetirar(_tipoRetiro);
            montoMaximo = montoMaximo - 10000;

            var resultado = ServicioRetiro.CalcularPrediccion(montoMaximo);

            var filas = new List<FilaPrediccion>();
            long totalDinero = 0;

            foreach (var den in resultado)
            {
                long subtotal = _cantidadRetiros * den.Cantidad;
                totalDinero += subtotal;

                filas.Add(new FilaPrediccion
                {
                    Etiqueta = $"Monto de ${_cantidadRetiros:N0} Billetes de $ {den.Valor:N0}",
                    Cantidad = $"Cantidad - {den.Cantidad}",
                    Subtotal = $"= $ {subtotal:N0}"
                });
            }

            listaPrediccion.ItemsSource  = filas;
            txtResumenRetiros.Text       = $"{_cantidadRetiros} retiro(s) × $ {_cantidadRetiros:N0}";
            txtTotalCajero.Text          = $"$ {totalDinero:N0}";

            panelCargando.Visibility  = Visibility.Collapsed;
            panelResultado.Visibility = Visibility.Visible;
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e) =>
            VentanaPrincipal.NavegarAResultado(_tipoRetiro, _numeroIngresado, _cantidadRetiros);
    }
}