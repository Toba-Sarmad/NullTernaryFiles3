using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NullTernaryFiles3
{
    internal class TernaryDemo
    {
        public static void Show()
        {
            int x = 15;
            int y = 5;

            string result = x > y ? "X är större än Y" : "X är mindre än Y";
            Console.WriteLine(result)   ;

            Console.Write("Mata in ditt namn: ");
            string name = Console.ReadLine();
            string result2 = name == "micke" ? "Hej " + name : "Känner inte dig!";
            Console.WriteLine(result2);

            Console.Write("Mata in lösenord: ");
            string passWord = Console.ReadLine();

            Console.WriteLine(passWord == "abc123" ? LoggedIn() : NotLoggedIn());


        }

        public static string LoggedIn()
        {
            return "Du är inloggad";
        }

        public static string NotLoggedIn()
        {
            return "Du är Inte inloggad, försök igen";
        }
    }
}
