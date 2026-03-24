using System;

namespace CajeroAutomatico.Modelos.Entidades
{
    public class ClaveGenerada
    {
        public string Valor { get; set; }
        public DateTime FechaGeneracion { get; set; }

        public ClaveGenerada(string valor)
        {
            Valor = valor;
            FechaGeneracion = DateTime.Now;
        }

        public bool EstaVigente(int segundosValidez = 60)
        {
            return (DateTime.Now - FechaGeneracion).TotalSeconds <= segundosValidez;
        }

        public int SegundosRestantes()
        {
            int restantes = 60 - (int)(DateTime.Now - FechaGeneracion).TotalSeconds;
            return restantes < 0 ? 0 : restantes;
        }
    }
}