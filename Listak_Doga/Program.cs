using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listak_Doga
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> szamok = new List<int>() { 12, -10, 38, 1, -6, 23, 9, -15 };
            List<int> paratlanSzamok = new List<int>();
            List<int> negSzamok = new List<int>();
            szamok.Remove(-6);
            szamok.Add(20);
            szamok.Add(30);
            foreach (int elem in szamok)
            {
                Console.Write($"{elem}, ");    
            }
            
            Console.Write($"\nLegkisebb elem:{szamok.Min()}"); 
            Console.Write($"\nLegnagyobb elem:{szamok.Max()}");
            Console.WriteLine();
            foreach (int elem in szamok) 
            {
                if (elem%2==0)
                {
                    Console.WriteLine($"Páratlan számok: {elem}, ");
                }
            }    
           
            


            Console.ReadKey();
        }
    }
}
