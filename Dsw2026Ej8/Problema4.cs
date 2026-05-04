using System;
using System.Collections.Generic;
using System.Text;

/*:
● Debe calcular el promedio solo con las notas que tengan valor.
● Si las tres notas son null, debe retornar 0.
● Si una nota tiene valor menor que 0 o mayor que 10, debe ignorarse.
● No debe lanzar excepción si alguna nota es null.*/

namespace Dsw2026Ej8
{
    public class Problema4
    {
        public double CalcularPromedio(int? nota1, int? nota2, int? nota3)
        {

            int?[] notasEntrada = { nota1, nota2, nota3 };

            double suma = 0;
            int n = 0;

            foreach (var nota in notasEntrada)
            {

                if (nota.HasValue && nota.Value >= 0 && nota.Value <= 10)
                {
                    suma += nota.Value;
                    n++;
                }
            }

            if (n == 0)
            {
                return 0;
            }
            return suma / n;
        }
    }
}