using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem11
{
    internal class ejer2
    {
        static void Main(string[] args)
        {
            int[] num = { -2, 5, -1, 0, 8, -6, 3 };

            Console.WriteLine("\nLista original: ");
            foreach (int i in num)
                Console.WriteLine(i);
            Console.WriteLine("\n\nLista reemplazada");
            for(int i = 0; i< num.Length; i++)
            {
                if (num[i]<0)
                {
                    num[i] = 0;
                }
                Console.WriteLine(num [1]+"");
            }
            Console.ReadKey();
        }
    }
}
