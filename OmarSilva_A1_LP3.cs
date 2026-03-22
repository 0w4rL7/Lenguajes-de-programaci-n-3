using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Declaracion de variables
            String nombre;
            String edad;
            String FechaNac;
            String carrera;
            String salir;

            Console.WriteLine("Bienvenidos a UMI/Universidad Corporativa Coppel");
            Console.WriteLine("\nIngresa los datos que se te piden.");
            Console.WriteLine("\nNombre completo: ");
            nombre = Console.ReadLine();
            Console.WriteLine("Edad: ");
            edad = Console.ReadLine();
            Console.WriteLine("Fecha de nacimiento (DD/MM/AAA): ");
            FechaNac = Console.ReadLine();
            Console.WriteLine("Carrera a la que deseas ingresar: ");
            carrera = Console.ReadLine();

            Console.WriteLine("\n\nGracias " + nombre + " por formar parte de UMI/Universidad Corporativa Coppel. \nBienvenido a la carrera de " + carrera + ".");
            Console.WriteLine("\nNombre: " + nombre + ".");
            Console.WriteLine("Edad: " + edad + ".");
            Console.WriteLine("Fecha de nacimiento: " + FechaNac + ".");
            Console.WriteLine("Carrera asignada: " + carrera + ".");
            Console.WriteLine("\n\n\n\n");

            Console.WriteLine("Presione Enter para salir.");
            salir = Console.ReadLine();


        }
    }
}
