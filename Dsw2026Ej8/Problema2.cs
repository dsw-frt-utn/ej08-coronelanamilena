using System;
using System.Collections.Generic;
using System.Text;

/*Condiciones:
● Total debe calcularse como quantity * unitPrice.
● Si quantity es menor o igual a 0, el total debe ser 0.
● El método debe usar una clase anónima dentro de su implementación.*/


namespace Dsw2026Ej8
{
    public class Problema2
    {
        public string CrearResumenVenta(long productCode, string productDescription, int quantity, decimal unitPrice)
        {
          
            decimal totalCalculado = quantity > 0 ? (quantity * unitPrice) : 0;

            var anonResumen = new
            {
                Code = productCode,
                Description = productDescription,
                Quantity = quantity,
                Total = totalCalculado
            };

            return $"{anonResumen.Code}-{anonResumen.Description}-{anonResumen.Total}";
        }
    }
}

