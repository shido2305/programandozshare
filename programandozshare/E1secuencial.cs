using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programandozshare
{
    namespace E1secuencial
    {
        public void Areatriangulo() {  
        

            //definir variables
            //1ra forma}
            double s;//semiperimetrp         
            //2da foma     
            //int area = 0;
            Console.WriteLine("--- Algoritmo Area Triangulo");
            Console.WriteLine("ongrese el ladop a: ");
            var a = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el lado a: ");
            var b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("ingrese el lado a: ");
            var test = int.TryParse(Console.ReadLine(), out int c);

            //proceso
            s = (a + b + c) / 2;
            var area = Math.Sqrt(s * (s - a) * (s - b) * (s - c));

            //salida de datos
            Console.WriteLine($"el area del triangulo segun lados {a},{b},{c} es {area}");
        }
    }
}