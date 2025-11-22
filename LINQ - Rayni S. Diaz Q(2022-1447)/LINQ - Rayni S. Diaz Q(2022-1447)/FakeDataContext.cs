using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class FakeDataContext
{
    public List<Estudiante> estudiantes {  get; set; }
    public FakeDataContext() 
    {
        estudiantes = new List<Estudiante>
        {
            new Estudiante { Id = 1, Nombre = "Ana", Edad = 20 },
            new Estudiante { Id = 2, Nombre = "Carlos", Edad = 22 },
            new Estudiante { Id = 3, Nombre = "Juan", Edad = 19 },
            new Estudiante { Id = 4, Nombre = "Maria", Edad = 21 }
        };
    }
}

