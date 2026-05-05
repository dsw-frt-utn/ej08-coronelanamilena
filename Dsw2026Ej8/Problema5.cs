using System;
using System.Collections.Generic;
using System.Text;

/*Condiciones:
● RetailSale retorna el importe sin descuento.
● WholesaleSale aplica un descuento del 10%.
● El método ObtenerImporteFinal debe llamar a sale.CalculateTotal().
● La resolución debe demostrar que se ejecuta el método correspondiente según el
tipo real del objeto recibido.*/

namespace Dsw2026Ej8
{

    public class Sale
    {
        public decimal MontoTotal { get; set; }
        public virtual decimal CalculateTotal() => MontoTotal;
    }

    public class RetailSale : Sale
    {
        public override decimal CalculateTotal()
        {
            return MontoTotal;
        }
    }
    public class WholesaleSale : Sale
    {
        public override decimal CalculateTotal()
        {
            return MontoTotal * 0.9m;
        }
    }

    public class Problema5
    {
        public decimal ObtenerImporteFinal(Sale sale)
        {
            return sale.CalculateTotal();
        }
    }
}