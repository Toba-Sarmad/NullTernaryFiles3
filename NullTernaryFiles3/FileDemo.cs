using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NullTernaryFiles3
{
    internal class FileDemo
    {
        public static void Show()
        {
            string[] mintop10;

            if(File.Exists("top10.txt"))
            {
                mintop10 = File.ReadAllLines("top10.txt");
            }
            else
            {
                mintop10 = new string[10];
            }


            

            while (true)
            {
                Console.Clear();
                for (int i = 0; i < mintop10.Length; i++)
                {
                    Console.WriteLine(i + " " + mintop10[i]);
                }

                Console.Write("Ange post: ");
                ConsoleKeyInfo key = Console.ReadKey();
                if(int.TryParse(key.KeyChar.ToString(), out int choosenNr))
                {
                    Console.WriteLine();
                    Console.Write("Fyll i en favoritsak: ");
                    mintop10[choosenNr] = Console.ReadLine();
                    File.WriteAllLines("top10.txt", mintop10);
                }
            }
        }
    }
}
