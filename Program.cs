
var tareas = new List<(string Nombre, int Prioridad)>
{
    ("Estudiar Git a fondo", 1),
    ("Hacer el deber", 2),
    ("Practicar GitHub", 3),
    ("Aprender Pull Requests", 4)
};

Console.WriteLine("===== GESTOR DE TAREAS =====");

Console.Write("Ingrese el nombre de la nueva tarea: ");
string nombre = Console.ReadLine()!;

Console.Write("Ingrese la prioridad (1: Alta, 2: Media, 3: Baja): ");
int prioridad = int.Parse(Console.ReadLine()!);

if (prioridad >= 1 && prioridad <= 3)
{
    tareas.Add((nombre, prioridad));
    Console.WriteLine("Tarea agregada correctamente.");
}
else
{
    Console.WriteLine("Prioridad no válida.");
}

Console.WriteLine("\n===== LISTA DE TAREAS =====");

foreach (var t in tareas.OrderBy(t => t.Prioridad))
{
    Console.WriteLine($"[{t.Prioridad}] {t.Nombre}");
}
