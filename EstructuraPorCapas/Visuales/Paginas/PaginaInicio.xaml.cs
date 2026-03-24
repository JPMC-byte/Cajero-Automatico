using System.Windows;
using System.Windows.Controls;
using CajeroAutomatico.Modelos.Entidades;

namespace CajeroAutomatico.EstructuraPorCapas.Visuales.Paginas
{
    public partial class PaginaInicio : Page
    {
        public PaginaInicio()
        {
            InitializeComponent();
        }

        private MainWindow VentanaPrincipal =>
            (MainWindow)Window.GetWindow(this);

        private void btnNequi_Click(object sender, RoutedEventArgs e)
        {
            VentanaPrincipal.NavegrarARegistro(TipoRetiro.Nequi);
        }

        private void btnAhorroALaMano_Click(object sender, RoutedEventArgs e)
        {
            VentanaPrincipal.NavegrarARegistro(TipoRetiro.AhorroALaMano);
        }

        private void btnCuentaAhorros_Click(object sender, RoutedEventArgs e)
        {
            VentanaPrincipal.NavegrarARegistro(TipoRetiro.CuentaAhorros);
        }
    }
}