
var tareas = new List<(string Nombre, int Prioridad, bool Completada)>
{
    ("Estudiar Git a fondo", 1, false),
    ("Hacer el deber", 2, false),
    ("Practicar GitHub", 3, false),
    ("Aprender Pull Requests", 2, false)
};

Console.WriteLine("===== GESTOR DE TAREAS =====");
Console.WriteLine("\n===== LISTA DE TAREAS =====");

int numero = 1;

foreach (var t in tareas.OrderBy(t => t.Prioridad))
{
    string estado = t.Completada ? "Completada" : "Pendiente";

    Console.WriteLine($"{numero}. [{t.Prioridad}] {t.Nombre} - {estado}");
    numero++;
}
