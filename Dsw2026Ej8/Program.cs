


namespace Dsw2026Ej8
{
    class Program
    {
        static void Main(string[] args)
        {
                // --- PRUEBA PROBLEMA 1 ---
                var p1 = new ProductHelper();
                Console.WriteLine(p1.ObtenerEtiquetaProducto(1, "Prod 1", 100m));

                // --- PRUEBA PROBLEMA 2 ---
                var p2 = new Problema2();
                Console.WriteLine(p2.CrearResumenVenta(2, "Prod 2", 5, 50m));

                // --- PRUEBA PROBLEMA 3 ---
                var p3 = new Problema3();
                var prod = new Product { Description = "Original" };
                Console.WriteLine(p3.CompararCopias(10, prod));

                // --- PRUEBA PROBLEMA 4 ---
                var p4 = new Problema4();
                Console.WriteLine($"Promedio: {p4.CalcularPromedio(8, 10, null)}");

                Console.WriteLine("\nPresioná Enter para salir...");
                Console.ReadLine();
            }
        }
    }


 

