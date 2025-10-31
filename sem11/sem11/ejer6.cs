using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem11
{
    internal class ejer6
    {
        static void Main(string[] args)
        {
            string[] nom = new string[5];
            int reg = 0;
            for(int i = 0; i<nom.Length;i++ )
            {
                Console.WriteLine($"Ingrese producto{reg+1}: ");
                string pro = Console.ReadLine();

                bool buscar = false;
                

                for(int j = 0; reg <nom.Length; j ++)
                {
                    if (nom[j] == pro)
                    {
                        Console.WriteLine("El producto ya existe.\n");
                        buscar = true;
                        break;
                    }
                }
                if (buscar == false) 
                {
                    nom[reg] = pro;
                    reg++;
                }
                Console.WriteLine("Lista de productos: ");
                foreach(string b in nom)
                

              
            }
        }
    }
}
