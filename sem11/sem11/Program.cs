using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] num = new int[5];

            for (int i =0; i< num.Length; i ++ )
            {
                Console.WriteLine($"Ingrese numero {i+1}: ");
                num[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("\nLista de numeros: ");
            foreach (int i in num )
            {
                Console.WriteLine(i +" ");
            }
            Console.ReadLine();
        }
    }
}
