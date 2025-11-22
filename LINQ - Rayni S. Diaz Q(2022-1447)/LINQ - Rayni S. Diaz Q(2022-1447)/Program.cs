using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//Por algunos motivos no tenia sql ni management instalado por ello uso una simulacion de conexion
class Program
{
    static void Main(string[] args)
    {
        // =========================
        // === PRACTICA 1 
        // =========================
        // Lista de números del 1 al 10
        List<int> numeros = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        // Consulta LINQ para obtener números pares
        var numerosPares = from numero in numeros
                            where numero % 2 == 0 // condición: divisible entre 2
                            select numero;
        Console.WriteLine("Numeros pares");
        foreach (var numero in numerosPares)
        {
            Console.WriteLine(numero);
        }
        // Consulta LINQ para números entre 4 y 7
        var entre4y7 = from n in numeros
                       where n >= 4 && n <= 7 // condición entre 4 y 7
                       select n;
        Console.WriteLine("Numeros entre 4 y 7");
        foreach(var entre in entre4y7) 
        { 
            Console.WriteLine(entre); 
        }
        // Consulta para obtener múltiplos de 2
        var multiplos2 = from n in numeros
                         where n % 2 == 0
                         select n;
        Console.WriteLine("Multiplos del 2");
        foreach (var multi2 in multiplos2)
        {
            Console.WriteLine(multi2);
        }
        // Consulta para obtener múltiplos de 3
        var multiplos3 = from n in numeros
                         where n % 3 == 0
                         select n;
        Console.WriteLine("Multiplos del 3");
        foreach (var multi3 in multiplos3) 
        {
            Console.WriteLine(multi3);
        }
        // =========================
        // === PRACTICA 2
        // =========================
        // Lista de objetos Estudiante
        List<Estudiante> estudiantes = new List<Estudiante>
        {
            new Estudiante { Id = 1, Nombre = "Ana", Edad = 20 },
            new Estudiante { Id = 2, Nombre = "Carlos", Edad = 22 },
            new Estudiante { Id = 3, Nombre = "Juan", Edad = 19 },
            new Estudiante { Id = 4, Nombre = "Maria", Edad = 21 }
        };
        // Consulta: estudiantes mayores de 20
        var mayores20 = from e in estudiantes
                        where e.Edad > 20
                        select e;
        Console.WriteLine("Mayores de 20");
        foreach (var mayo in mayores20)
        {
            Console.WriteLine(mayo);
        }
        // Consulta: ordenar estudiantes por nombre
        var ordenados = from e in estudiantes
                        orderby e.Nombre
                        select e;
        Console.WriteLine("Ordenados alfabeticamente");
        foreach (var orde in ordenados)
        {
            Console.WriteLine(orde);
        }
        // Consulta: solo nombres
        var nombres = from e in estudiantes
                        select e.Nombre;
        Console.WriteLine("Nombres");
        foreach (var nombre in nombres)
        { 
            Console.WriteLine(nombre); 
        }
        // =========================
        // === PRACTICA 3 (LINQ to SQL)
        // =========================
        // Se crea un contexto falso que simula la base de datos
        FakeDataContext db = new FakeDataContext();
        // Myores de 20
        var mayoresSQL = from e in db.estudiantes
                         where e.Edad > 20
                         select e;
        Console.WriteLine("Mayores de 20");
        foreach (var e in mayoresSQL)
        {
            Console.WriteLine(e);
        }
        //Ordenados por nombres
        var ordenSQL = from e in db.estudiantes
                       orderby e.Nombre
                       select e;

        Console.WriteLine("\nOrdenados por nombre:");
        foreach (var e in ordenSQL)
        {
            Console.WriteLine(e);
        }
        // Solo nombres
        var nombresSQL = from e in db.estudiantes
                         select e.Nombre;

        Console.WriteLine("\nNombres (Simulando SQL):");
        foreach (var n in nombresSQL)
        {
            Console.WriteLine(n);
        }
    }
}

