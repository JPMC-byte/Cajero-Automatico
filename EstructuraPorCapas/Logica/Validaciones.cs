using System.Text.RegularExpressions;
using CajeroAutomatico.Modelos.Entidades;

namespace CajeroAutomatico.EstructuraPorCapas.Logica
{
    public static class Validaciones
    {
        public static bool EsDigito(string caracter)
        {
            return Regex.IsMatch(caracter, @"^[0-9]$");
        }

        public static bool EsSoloDigitos(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return false;
            return Regex.IsMatch(texto, @"^\d+$");
        }

        public static bool ValidarTipoRetiro(string numero, TipoRetiro tipo, out string mensaje)
        {
            switch (tipo)
            {
                case TipoRetiro.Nequi:
                    return ValidarIngresoNequi(numero, out mensaje);

                case TipoRetiro.AhorroALaMano:
                    return ValidarIngresoAhorroALaMano(numero, out mensaje);

                case TipoRetiro.CuentaAhorros:
                    return ValidarIngresoCuentaAhorros(numero, out mensaje);

                default:
                    mensaje = "Tipo de retiro desconocido.";
                    return false;
            }
        }

        public static bool ValidarIngresoNequi(string numero, out string mensaje)
        {
            mensaje = string.Empty;

            if (!EsSoloDigitos(numero))
            {
                mensaje = "Solo se permiten dígitos numéricos.";
                return false;
            }
            if (numero.Length != 10)
            {
                mensaje = "El número NEQUI debe tener exactamente 10 dígitos.";
                return false;
            }

            return true;
        }

        public static bool ValidarIngresoAhorroALaMano(string numero, out string mensaje)
        {
            mensaje = string.Empty;

            if (!EsSoloDigitos(numero))
            {
                mensaje = "Solo se permiten dígitos numéricos.";
                return false;
            }
            if (numero.Length != 11)
            {
                mensaje = "El número debe tener exactamente 11 dígitos.";
                return false;
            }
            if (numero[0] != '0' && numero[0] != '1')
            {
                mensaje = "El primer dígito debe ser 0 o 1.";
                return false;
            }
            if (numero[1] != '3')
            {
                mensaje = "El segundo dígito debe ser 3.";
                return false;
            }

            return true;
        }

        public static bool ValidarIngresoCuentaAhorros(string numero, out string mensaje)
        {
            mensaje = string.Empty;

            if (!EsSoloDigitos(numero))
            {
                mensaje = "Solo se permiten dígitos numéricos.";
                return false;
            }
            if (numero.Length != 11)
            {
                mensaje = "El número de cuenta debe tener exactamente 11 dígitos.";
                return false;
            }

            return true;
        }

        public static bool CumpleSoloDigitos(string numero)
        {
            return numero.Length == 0 || EsSoloDigitos(numero);
        }

        public static bool CumpleLongitud(string numero, int longitud)
        {
            return numero.Length == longitud;
        }

        public static bool CumplePrimerDigito(string numero, params char[] digitosValidos)
        {
            if (numero.Length == 0) return true;
            return Array.IndexOf(digitosValidos, numero[0]) >= 0;
        }

        public static bool CumpleSegundoDigito(string numero, char digitoRequerido)
        {
            if (numero.Length < 2) return true;
            return numero[1] == digitoRequerido;
        }

        public static bool ValidarClave(string clave, TipoRetiro tipo, out string mensaje)
        {
            mensaje = string.Empty;
            int longitudEsperada = tipo == TipoRetiro.Nequi ? 6 : 4;

            if (!EsSoloDigitos(clave))
            {
                mensaje = "La clave solo debe contener dígitos numéricos.";
                return false;
            }
            
            if (clave.Length != longitudEsperada)
            {
                mensaje = $"La clave debe tener exactamente {longitudEsperada} dígitos.";
                return false;
            }

            return true;
        }
    }

    
}