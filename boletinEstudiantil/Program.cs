using System;
namespace BoletinEstudiantil
{
    class program 
    {
        static void Main(string[] args)
        {
            Console.WriteLine("inserte la matricula del estudiante");
            string matricula = Console.ReadLine();
            Console.WriteLine("Inserte el nombre del estudiante");
            string nombre= Console.ReadLine();
            Console.WriteLine("inserte las 5 calificaciones del estudiante");
            int c1 = int.Parse(Console.ReadLine());
            int c2 = int.Parse(Console.ReadLine());
            int c3 = int.Parse(Console.ReadLine());
            int c4 = int.Parse(Console.ReadLine());
            int c5 = int.Parse(Console.ReadLine());

            int ct=c1+c2+c3+c4+c5;
            int promedio = ct / 5;

            Console.WriteLine("----BOLETIN ESTUDIANTIL----");
            Console.WriteLine("nombre del estudiante:"+nombre);
            Console.WriteLine("matricula:" + matricula);
            Console.WriteLine("parcial 1:" + c1);
            Console.WriteLine("practica 1:" + c2);
            Console.WriteLine("parcial 2:" + c3);
            Console.WriteLine("practica 2:" + c4);
            Console.WriteLine("examen final:" + c5);
            Console.WriteLine("promedio:" + promedio);




        }
    }

}
