


namespace Dsw2026Ej8
{
    class Program
    {
        static void Main(string[] args)
        { 

            // Test P1
            var p1 = new ProductHelper();
            string etiqueta = p1.ObtenerEtiquetaProducto(005, "Cargador usb", 1500.50m);
            Console.WriteLine("Problema 1");
            Console.WriteLine(etiqueta);
            Console.WriteLine("--------------------------------------------");

            // Test P2
            var p2 = new Problema2();
            string resumen = p2.CrearResumenVenta(500, "Mouse inalambrico", 3, 1200m);
            Console.WriteLine("Problema 2");
            Console.WriteLine(resumen);
            Console.WriteLine("--------------------------------------------");

            // Test P3
            var p3 = new Problema3();
            var miProducto = new Product { Description = "NUEVA descripcion" };
            string newDesc = p3.CompararCopias(10, miProducto);
            Console.WriteLine("Problema 3");
            Console.WriteLine(newDesc);
            Console.WriteLine("--------------------------------------------");

            // P4
            var p4 = new Problema4();
            double prom = p4.CalcularPromedio(8, 12, null); 
            Console.WriteLine("Problema 4");
            Console.WriteLine($"Promedio: {prom}");
            Console.WriteLine("--------------------------------------------");

            // P5
            var p5 = new Problema5();
            Sale importeSDesc = new WholesaleSale { MontoTotal = 1000m };
            Sale importeDesc = new RetailSale { MontoTotal = 1000m };
            Console.WriteLine("Problema 5");
            Console.WriteLine($"Importe con 10% descuento: {p5.ObtenerImporteFinal(importeDesc)}"); 
            Console.WriteLine($"Importe sin descuento: {p5.ObtenerImporteFinal(importeSDesc)}");    
            Console.WriteLine("--------------------------------------------");

            // P6

            var p6 = new Problema6();
            string codNormalizado = p6.NormalizarCodigoProducto("a b 32 x x ");
            string codNull = p6.NormalizarCodigoProducto(null);
            Console.WriteLine("Problema 6");
            Console.WriteLine($"Normalizado: {codNormalizado}");

            if (codNull == "SIN-CODIGO")
            {
                Console.WriteLine($"Caso Null: {codNull}"); 
            }

            Console.WriteLine("--------------------------------------------");

            Console.WriteLine("Presioná cualquier tecla para cerrar...");
            Console.ReadLine();
        } 
    }}

        


 

