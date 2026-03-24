namespace CajeroAutomatico.Modelos.Entidades
{
    public class Denominacion
    {
        public int Valor { get; set; }      
        public int Cantidad { get; set; }   

        public Denominacion(int valor)
        {
            Valor = valor;
            Cantidad = 0;
        }
    }
}