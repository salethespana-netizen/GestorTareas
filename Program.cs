
var tareas = new List<(string Nombre, int Prioridad, bool Completada)>();

int opcion = 0;

while (opcion != 5)
{
    Console.WriteLine("\n===== MI GESTOR DE TAREAS PERSONAL =====");
    Console.WriteLine("1. Agregar tarea");
    Console.WriteLine("2. Listar tareas");
    Console.WriteLine("3. Marcar tarea como completada");
    Console.WriteLine("4. Eliminar tarea");
    Console.WriteLine("5. Salir");
    Console.Write("Seleccione una opción: ");

    if (!int.TryParse(Console.ReadLine(), out opcion))
    {
        Console.WriteLine("Ingrese una opción válida.");
        opcion = 0;
        continue;
    }

    switch (opcion)
    {
        case 1:
            Console.Write("Ingrese el nombre de la tarea: ");
            string nombre = Console.ReadLine()!;

            Console.Write("Ingrese prioridad (1: Alta, 2: Media, 3: Baja): ");

            if (int.TryParse(Console.ReadLine(), out int prioridad) &&
                prioridad >= 1 && prioridad <= 3 &&
                !string.IsNullOrWhiteSpace(nombre))
            {
                tareas.Add((nombre, prioridad, false));
                Console.WriteLine("Tarea agregada correctamente.");
            }
            else
            {
                Console.WriteLine("Nombre o prioridad no válidos.");
            }
            break;

        case 2:
            Console.WriteLine("\n===== LISTA DE TAREAS =====");

            if (tareas.Count == 0)
            {
                Console.WriteLine("No hay tareas registradas.");
            }
            else
            {
                var ordenadas = tareas
                    .Select((t, i) => (Tarea: t, Indice: i))
                    .OrderBy(x => x.Tarea.Prioridad);

                foreach (var item in ordenadas)
                {
                    string estado = item.Tarea.Completada ? "Completada" : "Pendiente";
                    Console.WriteLine($"{item.Indice + 1}. [{item.Tarea.Prioridad}] {item.Tarea.Nombre} - {estado}");
                }
            }
            break;

        case 3:
            Console.Write("Ingrese el número de la tarea: ");

            if (int.TryParse(Console.ReadLine(), out int numeroCompletar) &&
                numeroCompletar >= 1 && numeroCompletar <= tareas.Count)
            {
                var tarea = tareas[numeroCompletar - 1];
                tareas[numeroCompletar - 1] = (tarea.Nombre, tarea.Prioridad, true);
                Console.WriteLine("Tarea marcada como completada.");
            }
            else
            {
                Console.WriteLine("Número de tarea no válido.");
            }
            break;

        case 4:
            Console.Write("Ingrese el número de la tarea que desea eliminar: ");

            if (int.TryParse(Console.ReadLine(), out int numeroEliminar) &&
                numeroEliminar >= 1 && numeroEliminar <= tareas.Count)
            {
                tareas.RemoveAt(numeroEliminar - 1);
                Console.WriteLine("Tarea eliminada correctamente.");
            }
            else
            {
                Console.WriteLine("Número de tarea no válido.");
            }
            break;

        case 5:
            Console.WriteLine("Gracias por utilizar GestorTareas.");
            break;

        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
}
