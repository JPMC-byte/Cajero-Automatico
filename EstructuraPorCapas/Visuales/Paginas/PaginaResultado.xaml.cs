using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using CajeroAutomatico.EstructuraPorCapas.Logica;
using CajeroAutomatico.Modelos.Entidades;

namespace CajeroAutomatico.EstructuraPorCapas.Visuales.Paginas
{
    public partial class PaginaResultado : Page
    {
        private readonly TipoRetiro _tipoRetiro;
        private readonly string _numeroIngresado;
        private readonly int _monto;
        public PaginaResultado(TipoRetiro tipo, string numero, int monto)
        {
            InitializeComponent();
            MostrarResultado(tipo, numero, monto);
            _tipoRetiro      = tipo;
            _numeroIngresado = numero;
            _monto           = monto;
        }

        private MainWindow VentanaPrincipal =>
            (MainWindow)Window.GetWindow(this);

        private void MostrarResultado(TipoRetiro tipo, string numero, int monto)
        {
            Retiro retiro = ServicioRetiro.EjecutarRetiro(tipo, numero, monto);
            txtDatoTipo.Text  = tipo switch
            {
                TipoRetiro.Nequi         => "NEQUI",
                TipoRetiro.AhorroALaMano => "AHORRO A LA MANO",
                TipoRetiro.CuentaAhorros => "CUENTA DE AHORROS",
                _                        => tipo.ToString()
            };

            txtTipoRetiro.Text  = $"RETIRO {txtDatoTipo.Text}";
            txtDatoHex.Text     = retiro.Identificador;
            txtDatoFecha.Text   = retiro.FechaHora.ToString("dd/MM/yyyy  HH:mm:ss");
            txtDatoMonto.Text   = $"$ {retiro.Resultado.MontoEntregado:N0}";

            var filas = new List<FilaBillete>();
            int totalBilletes = 0;

            foreach (var den in retiro.Resultado.BilletesEntregados)
            {
                filas.Add(new FilaBillete
                {
                    Etiqueta  = $"Billetes de $ {den.Valor:N0}",
                    Cantidad  = $"x {den.Cantidad}"
                });
                totalBilletes += den.Cantidad;
            }

            listaBilletes.ItemsSource = filas;
            txtTotalBilletes.Text     = totalBilletes.ToString();
        }

        private void btnPrediccion_Click(object sender, RoutedEventArgs e)
        {
            VentanaPrincipal.NavegarAPrediccion(_tipoRetiro, _numeroIngresado, _monto);
        }

        private void btnNuevoRetiro_Click(object sender, RoutedEventArgs e)
        {
            VentanaPrincipal.NavegarAInicio();
        }
    }
}