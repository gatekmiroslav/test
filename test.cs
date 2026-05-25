using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {


 
                int[] cisla = { 3, 8, 15, 4, 7, 12 };

                for (int i = 0; i < cisla.Length; i++)
                {
                    if (cisla[i] % 2 == 0)
                    {
                        Console.WriteLine(cisla[i] + " je sudé");
                    }
                    else
                    {
                        Console.WriteLine(cisla[i] + " je liché");
                    }
                }

                Console.ReadLine();







            }
    }
}
