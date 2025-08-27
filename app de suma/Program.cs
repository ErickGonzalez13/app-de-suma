using System;

namespace SumaDeDosNumeros
{
    class program
    {
        static void Main(string[]args)
        {
            //declarar variables
            int num1, num2, resultado;

            //pedir al usuario que ingrese el primer numero
            Console.WriteLine("ingrese el primer numero:");

            num1 = Convert.ToInt32(Console.ReadLine());

            //pedir al usuario que ingrese el segundo numero
            Console.WriteLine("ingrese el segundo numero:");

            num2 = Convert.ToInt32(Console.ReadLine());

            //calcular la suma
            resultado = num1 + num2;

            //mostrar el resultado
            Console.WriteLine("la suma de los 2 numeros es: " + resultado);

            //pausar la consola
            Console.ReadKey();

        }

    }

}
