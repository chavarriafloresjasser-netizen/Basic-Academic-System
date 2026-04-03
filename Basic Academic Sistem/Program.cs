using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Iniciando pruebas de clases...");

        try
        {
            var student1 = new Student("Alice", 123456, 1000001);
            var student2 = new Student("Bob", 234567, 2000002);
            var teacher1 = new Teacher("Dr. Smith", 345678, "Mathematics");
            var course1 = new Course("Programación", 30);

            student1.DisplayInformation();
            student2.DisplayInformation();
            teacher1.DisplayInformation();

            Console.WriteLine($"Curso: {course1.CourseName}, Capacidad: {course1.MaxCapacity}");

            bool enrolled1 = Course.Enrollment(course1, student1, student1.Carnet);
            Console.WriteLine($"Comprobación de matrícula para carnet {student1.Carnet}: {enrolled1}");

            bool enrolledNon = Course.Enrollment(course1, student1, 9999999);
            Console.WriteLine($"Comprobación de matrícula para carnet no existente: {enrolledNon}");

            // Prueba de errores controlados
            try
            {
                var badStudent = new Student("", 11111, 123); // nombre inválido y identificación pequeña
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error esperado al crear estudiante inválido: {ex.Message}");
            }

            try
            {
                // Intentar asignar el mismo carnet (debería lanzar porque ya está en la lista de la instancia)
                student1.Carnet = student1.Carnet;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error esperado al reasignar carnet duplicado: {ex.Message}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error durante las pruebas: {ex.Message}");
        }

        Console.WriteLine("Pruebas finalizadas.");
    }
}
