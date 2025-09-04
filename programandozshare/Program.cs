using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programandozshare
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //mostrar un mensaje
            Console.WriteLine("bienvenido a c#");
            //definir variable
            int a, b, suma;

            //--entrada de datos
            //solicitando datos
            Console.WriteLine("ingrese el primer numero");
            //guarar datos
            a = Convert.ToInt32(Console.ReadLine());

            //sñeccion de datos
            Console.WriteLine("ingrese el segundo numero");

            //guardar los datos
            b = Convert.ToInt32(Console.ReadLine());
            //proceso
            suma = a + b;

            //salida de datos
            Console.WriteLine("ña sumas es: " + suma);
            Console.WriteLine($"la suma de {a} + {b} = {suma}");



            //pausar para mostrar resultados
            Console.ReadKey();
        }
    }
}
