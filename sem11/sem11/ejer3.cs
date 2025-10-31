using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem11
{
    internal class ejer3
    {
        static void Main(string[] args)
        {
            int[] num = {10, 50, 6, 3, 7, 20 };
            Console.WriteLine("Lista de numeros: ");
            foreach (int i in num) 
            Console.WriteLine(i);
            int minimo = num[0];
            int maximo = num[0];

            for(int i= 1; i<num.Length; i++)
            {
                if (num[i] < minimo)
                    minimo = num[i];
                if (num[i] > maximo)
                    maximo = num[i];
            }
            Console.WriteLine("\n\nMinimo: "+ minimo);
            Console.WriteLine("Maximo: "+maximo);
            Console.ReadKey();
        }
    }
}
