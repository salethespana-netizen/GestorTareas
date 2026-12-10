
var tareas = new List<(string Nombre, int Prioridad, bool Completada)>
{
    ("Estudiar Git a fondo", 1, false),
    ("Hacer el deber", 2, false),
    ("Practicar GitHub", 3, false),
    ("Aprender Pull Requests", 2, false)
};

Console.WriteLine("===== GESTOR DE TAREAS =====");

Console.WriteLine("\n===== LISTA DE TAREAS =====");

for (int i = 0; i < tareas.Count; i++)
{
    string estado = tareas[i].Completada ? "Completada" : "Pendiente";

    Console.WriteLine($"{i + 1}. [{tareas[i].Prioridad}] {tareas[i].Nombre} - {estado}");
}

Console.Write("\nIngrese el número de la tarea que desea completar: ");
int numero = int.Parse(Console.ReadLine()!);

if (numero >= 1 && numero <= tareas.Count)
{
    var tarea = tareas[numero - 1];

    tareas[numero - 1] = (tarea.Nombre, tarea.Prioridad, true);

    Console.WriteLine("Tarea marcada como completada.");
}
else
{
    Console.WriteLine("Número de tarea no válido.");
}

Console.WriteLine("\n===== ESTADO ACTUALIZADO =====");

for (int i = 0; i < tareas.Count; i++)
{
    string estado = tareas[i].Completada ? "Completada" : "Pendiente";

    Console.WriteLine($"{i + 1}. [{tareas[i].Prioridad}] {tareas[i].Nombre} - {estado}");
}
