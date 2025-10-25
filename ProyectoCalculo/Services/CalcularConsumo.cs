using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoCalculo.Services
{
    public class CalcularConsumo
    {
        public double CalcularConsumoVehiculos(double distanciaKm, double pendiente, double consumoBaseL100 )
        {
            // factor por pendiente (ajústalo a tu modelo)
            double factorPendiente = 1.0 + pendiente;

            // (distancia/100)*L/100km * factor
            return (distanciaKm / 100.0) * consumoBaseL100 * factorPendiente;
        }
    }
}