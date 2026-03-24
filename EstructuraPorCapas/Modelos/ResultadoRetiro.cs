using System.Collections.Generic;

namespace CajeroAutomatico.Modelos.Entidades
{
    public class ResultadoRetiro
    {
        public int MontoSolicitado { get; set; }
        public int MontoEntregado { get; set; }
        public List<Denominacion> BilletesEntregados { get; set; }
        public bool Exitoso { get; set; }
        public string Mensaje { get; set; }

        public ResultadoRetiro()
        {
            BilletesEntregados = new List<Denominacion>();
            Mensaje = string.Empty;
        }
    }
}