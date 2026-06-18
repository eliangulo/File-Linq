using System;
using System.Collections.Generic;
using System.Text;

namespace PracticasPersonales_Programacion2.practica_recuperatorio
{
    public class Simulacro01
    {
        List<Alumno> alumnos = new List<Alumno>
        {
            new Alumno { Id = 1, Nombre = "Ana",     Apellido = "Torres",   Promedio = 8.5m,  Ciudad = "Córdoba" },
            new Alumno { Id = 2, Nombre = "Bruno",   Apellido = "Alvarez",  Promedio = 6.0m,  Ciudad = "Rosario" },
            new Alumno { Id = 3, Nombre = "Camila",  Apellido = "Rios",     Promedio = 9.2m,  Ciudad = "Córdoba" },
            new Alumno { Id = 4, Nombre = "Ariel",   Apellido = "Mendoza",  Promedio = 4.5m,  Ciudad = "Mendoza" },
            new Alumno { Id = 5, Nombre = "Luciana", Apellido = "Ferreira", Promedio = 7.8m,  Ciudad = "Córdoba" },
            new Alumno { Id = 6, Nombre = "Augusto", Apellido = "Paz",      Promedio = 5.1m,  Ciudad = "Rosario" },
            new Alumno { Id = 7, Nombre = "Aldana",  Apellido = "Vega",     Promedio = 9.0m,  Ciudad = "Mendoza" },
            new Alumno { Id = 8, Nombre = "Tomás",   Apellido = "Quiroga",  Promedio = 6.5m,  Ciudad = "Córdoba" },
        };

        List<string> materias = new List<string> { "Programación", "Base de Datos", "Redes" };

        public Simulacro01()
        {
            var ruta = @"C:\Eliana\PracticasPersonales-Programacion2-master\PracticasPersonales-Programacion2\practica-recuperatorio";
            if (!Directory.Exists(ruta))
            {
                Directory.CreateDirectory(ruta);
                Console.WriteLine("Directorio creado.");
            }
            else
            {
                Console.WriteLine("El directorio ya existe.");
            }

            var rutaArchivo = Path.Combine(ruta, "listaAlumnosNuevos.txt");
            var stringBuilder = new StringBuilder();
            foreach (Alumno alumnos in alumnos)
            {
                var id = alumnos.Id.ToString().PadLeft(5, '0');
                var nombre = alumnos.Nombre.ToString().PadRight(10);
                var promedio = alumnos.Promedio.ToString("0.00").Replace(".", ",").PadLeft(10);

                stringBuilder.AppendLine($"{id} - {nombre} - {promedio}");
            }
            using (var stream2 = new StreamWriter(rutaArchivo, append: false))
            {
                stream2.Write(stringBuilder.ToString());
            }
            ;

            var contenido1 = File.ReadLines(rutaArchivo);
            var i = 1;
            foreach (var renglon in contenido1)
            {
                Console.WriteLine(i.ToString() + "-" + renglon);
                i++;
            }

            var stream = new System.IO.StreamWriter(path: rutaArchivo, append: true);
            stream.WriteLine("nueva linea");
            stream.Dispose();

            var contenido = File.ReadAllText(rutaArchivo);
            Console.WriteLine(contenido);

            //linq
            var totalAlumnos = alumnos.Count();
            Console.WriteLine($"la cantidad de alumnos es {totalAlumnos}");

            var ordenado = alumnos.Select(p => new { nombre = p.Nombre, apellido = p.Apellido })
                .OrderByDescending(p => p.apellido).ToList();
            foreach (var item in ordenado)
            {
                Console.WriteLine($"Nombre: {item.nombre} - Apellido: {item.apellido}");
            }

            Console.WriteLine("Empieza con A y termiona con o");
            var alumA = alumnos
                .Where(p =>
                p.Nombre.Substring(0, 1) == "A" && p.Nombre.Substring(p.Nombre.Length - 1, 1) == "o")
                .FirstOrDefault();

            if (alumA != null)
            {

                Console.WriteLine($"El nombre es:{alumA.Nombre}");
            }
            else
            {
                Console.WriteLine("No existe nombre buscado");
            }
            Console.WriteLine("con indice");
            var ordenar = alumnos
                .Select((p, indice) => new
                {
                    Orden = indice + 1,
                    Nombre = p.Nombre,
                    Promedio = p.Promedio

                }).OrderBy(p => p.Promedio).ToList();

            foreach (var item in ordenar)
            {
                Console.WriteLine($"{item.Orden}-{item.Nombre}-{item.Promedio}");
            }
            Console.WriteLine("promedio general");
            var generalPromedio = alumnos.Average(p => p.Promedio);
            Console.WriteLine(generalPromedio);

            var prodCarte = alumnos
                .SelectMany(p => materias, (alumno, materias) => new
                {
                    Nombre = alumno.Nombre,
                    materia = materias

                });
        }
    }
    public class Alumno
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public decimal Promedio { get; set; }
        public string Ciudad { get; set; } = string.Empty;
    }
}
