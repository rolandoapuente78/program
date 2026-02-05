
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string respuesta = "";
            do
            {
                Console.Clear();

                string oracion = "";
                int vocal_a = 0;
                int vocal_e = 0;
                int vocal_i = 0;
                int vocal_o = 0;
                int vocal_u = 0;


                Console.Write("Escribe una oracion: ");
                oracion = Console.ReadLine();

                for (int i = 0; i < oracion.Length; i++)
                {
                    if (oracion.Substring(i, 1) == "a" || oracion.Substring(i, 1) == "A")
                    {
                        vocal_a++;
                    }
                    else if (oracion.Substring(i, 1) == "e" || oracion.Substring(i, 1) == "E")
                    {
                        vocal_e++;
                    }
                    else if (oracion.Substring(i, 1) == "i" || oracion.Substring(i, 1) == "I")
                    {
                        vocal_i++;
                    }
                    else if (oracion.Substring(i, 1) == "o" || oracion.Substring(i, 1) == "O")
                    {
                        vocal_o++;
                    }
                    else if (oracion.Substring(i, 1) == "u" || oracion.Substring(i, 1) == "U")
                    {
                        vocal_u++;
                    }
                }

                Console.WriteLine("\nEstas fueron las vocales que encontre: " +
                    "\nVocal a : " + vocal_a +
                    "\nVocal e : " + vocal_e +
                    "\nVocal i : " + vocal_i +
                    "\nVocal o : " + vocal_o +
                    "\nVocal u : " + vocal_u);

                Console.Write("\n\nDesea repetir el progama? (si/no)");
                respuesta = Console.ReadLine(); 

            } while (respuesta == "si");

        }
    }
}
