using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace NullTernaryFiles3
{
    internal class NullDemo
    {
        public static void Show()
        {
            string enText = null;
            // Console.WriteLine(enText.Length); Fungerar inte!

            string[] minArray = new string[5];

            minArray[2] = "Micke";

            for (int i = 0; i < minArray.Length; i++)
            {
                Console.WriteLine(minArray[i] == null ? "Inget värde" : minArray[i].ToUpper());


                //if (minArray[i] == null)
                //{
                //    Console.WriteLine("Inget värde");
                //}
                //else
                //{
                //    Console.WriteLine(minArray[i].ToUpper());
                //}
            }
        }
    }
}
