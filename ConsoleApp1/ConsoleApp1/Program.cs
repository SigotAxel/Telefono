using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Telefono t1 = new Telefono("s3", "lg");
            Telefono t2 = new Telefono("S25","Samsung");

            t1.NumeroTelefonico = "12312312312";
            t2.NumeroTelefonico = "423421231";
            t1.CodigoOperador = 2;
            t2.CodigoOperador = 5;

         

            
            Console.WriteLine();
            Console.WriteLine(t1.ToString());
            Console.WriteLine(t2.ToString());

           
            Console.WriteLine();
            Console.WriteLine(t1.Llamar());
            Console.WriteLine(t2.Llamar("Juan"));



            Console.ReadKey();
        }

        
    }
}
