namespace CajeroAutomatico.Modelos.Entidades
{
    public class Denominacion
    {
        public int Valor { get; set; }      // Ej: 10000, 20000, 50000, 100000
        public int Cantidad { get; set; }   // Cuántos billetes de ese valor se entregan

        public Denominacion(int valor)
        {
            Valor = valor;
            Cantidad = 0;
        }
    }
}