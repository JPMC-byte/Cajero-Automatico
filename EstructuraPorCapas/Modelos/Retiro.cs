namespace CajeroAutomatico.Modelos.Entidades
{
    public class Retiro
    {
        public TipoRetiro Tipo { get; set; }
        public required string Identificador { get; set; }
        public ClaveGenerada Clave { get; set; }
        public required ResultadoRetiro Resultado { get; set; }
        public DateTime FechaHora { get; set; }
    }
}