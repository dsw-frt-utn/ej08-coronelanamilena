


namespace Dsw2026Ej8
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Instanciamos tu clase ProductHelper
            ProductHelper helper = new ProductHelper();

            // 2. Llamamos al método (la 'm' al final del número es obligatoria en C# para los decimales)
            string etiqueta = helper.ObtenerEtiquetaProducto(101, "Cámara Fotográfica", 120000.50m);

            // 3. Imprimimos el resultado
            Console.WriteLine("=== Prueba del Problema 1 ===");
            Console.WriteLine(etiqueta);

            // 4. Pausamos la consola para que no se cierre de golpe y puedas leer el resultado
            Console.WriteLine("\nPresioná la tecla Enter para salir...");
            Console.ReadLine();
        }
    }
}
 

