using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class ConsoleLibrary
    {
        public static void separator()
        {
            for (int i = 0; i < 30; i++)
            {
                Console.Write("=-");
            }
            Console.WriteLine("=");
        }
    }
}
