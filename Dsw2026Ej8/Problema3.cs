using System;
using System.Collections.Generic;
using System.Text;

/*El método debe:
1. Copiar originalValue en una variable local.
2. Incrementar solo la copia.
3. Copiar la referencia de product en otra variable local.
4. Modificar la descripción del producto copiado mediante el método disponible en la
clase.
5. Retornar una cadena con el formato:
valorOriginal-valorCopia-descripcionProducto
*/


namespace Dsw2026Ej8
{
    public class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int copiaValue = originalValue;

            copiaValue++;

            Product copiaProduct = product;

         
            copiaProduct.ModificarDescripcion("La descripcion de la copia del producto ha sido modificada");

            return $"{originalValue}-{copiaValue}-{product.Description}";
        }
    }
}

