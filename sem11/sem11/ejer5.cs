using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem11
{
    internal class ejer5
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingreser la cantidad de numeros");
            int cant = int.Parse(Console.ReadLine());

            int[] num = new int[cant];
            int suma = 0;
            for (int i = 0; i < cant; i++)
            {
                Console.WriteLine($"Ingrese numero {i + 1}: ");
                num[i] = int.Parse(Console.ReadLine());
                suma+= num[i];
            }
            Console.WriteLine("\nSuma: " + suma);
            Console.ReadKey();
        }
    }
}
