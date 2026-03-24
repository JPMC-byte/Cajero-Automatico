using System.Text.RegularExpressions;
using CajeroAutomatico.Modelos.Entidades;

namespace CajeroAutomatico.EstructuraPorCapas.Logica
{
    public class ServicioRetiro
    {
        private static readonly int[] Billetes = { 10000, 20000, 50000, 100000 };

        public static Retiro EjecutarRetiro(TipoRetiro tipo, string numeroIngresado, int monto)
        {
            var resultado    = CalcularAcarreo(monto);
            string vectorHex = GenerarNumeroHex(numeroIngresado);

            return new Retiro
            {
                Tipo         = tipo,
                Identificador = vectorHex,
                Clave        = new ClaveGenerada("****"),
                FechaHora    = DateTime.Now,
                Resultado    = resultado
            };
        }

        private static ResultadoRetiro CalcularAcarreo(int monto)
        {
            var resultado = new ResultadoRetiro
            {
                MontoSolicitado = monto,
                Exitoso         = false
            };

            var conteo = new Dictionary<int, int>();
            foreach (int b in Billetes)
                conteo[b] = 0;

            int n        = Billetes.Length;
            int restante = monto;

            while (restante > 0)
            {
                bool algunoUsado = false;
                for (int i = 0; i < n && restante > 0; i++)
                {
                    for (int j = i; j < n && restante > 0; j++)
                    {
                        int billete = Billetes[j];

                        if (billete > restante)
                        {
                            break;
                        }

                        restante        -= billete;
                        conteo[billete] += 1;
                        algunoUsado      = true;
                    }
                }

                if (!algunoUsado) break;
            }

            foreach (int billete in Billetes)
            {
                if (conteo[billete] > 0)
                {
                    resultado.BilletesEntregados.Add(new Denominacion(billete)
                    {
                        Cantidad = conteo[billete]
                    });
                }
            }

            resultado.MontoEntregado = monto - restante;
            resultado.Exitoso        = restante == 0;
            resultado.Mensaje        = resultado.Exitoso
                ? "Retiro exitoso. Puede tomar su dinero."
                : "No fue posible completar el retiro.";

            return resultado;
        }

        public static List<Denominacion> CalcularPrediccion(int montoTotal)
        {
            var resultado = CalcularAcarreo(montoTotal);
            return resultado.BilletesEntregados;
        }

        private static string GenerarNumeroHex(string numero)
        {
        return numero.PadLeft(16, '0');
        }

        public static int MontoMaximoARetirar(TipoRetiro tipo)
        {
            int limiteMaximo = tipo == TipoRetiro.CuentaAhorros ? 2000000 : 2700000;
            return limiteMaximo;
        }
    }
}