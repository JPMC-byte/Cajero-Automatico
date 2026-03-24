using System.Windows;
using System.Windows.Input;
using CajeroAutomatico.Modelos.Entidades;
using CajeroAutomatico.EstructuraPorCapas.Visuales.Paginas;

namespace CajeroAutomatico.EstructuraPorCapas.Visuales
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {            
            InitializeComponent();
            MarcoNavegacion.Navigate(new PaginaInicio());
        }

        public void NavegrarARegistro(TipoRetiro tipo)
        {
            MarcoNavegacion.Navigate(new RegistroNumero(tipo));
        }

        public void NavegarAInicio()
        {
            MarcoNavegacion.Navigate(new PaginaInicio());
        }

        public void NavegarAClave(TipoRetiro tipo, string numero)
        {
            MarcoNavegacion.Navigate(new RegistroClave(tipo, numero));
        }

        public void NavegarARegistro(TipoRetiro tipo)
        {
            MarcoNavegacion.Navigate(new RegistroNumero(tipo));
        }

        public void NavegarAMonto(TipoRetiro tipo, string numero)
        {
            MarcoNavegacion.Navigate(new RegistroMonto(tipo, numero));
        }

        public void NavegarAMontoPersonalizado(TipoRetiro tipo, string numero)
        {
            MarcoNavegacion.Navigate(new MontoPersonalizado(tipo, numero));
        }

        public void NavegarAResultado(TipoRetiro tipo, string numero, int monto)
        {
            MarcoNavegacion.Navigate(new PaginaResultado(tipo, numero, monto));
        }

        public void NavegarAPrediccion(TipoRetiro tipo, string numero, int monto)
        {
            MarcoNavegacion.Navigate(new PrediccionBilletes(tipo, numero, monto));
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void btnMinimizar_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}