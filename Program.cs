var tareas = new List<(string Nombre, int Prioridad)>
{
    ("Estudiar Git a fondo", 1),
    ("Hacer el deber", 2),
    ("Practicar GitHub", 3),
    ("Aprender Pull Requests", 4)
};

foreach (var t in tareas.OrderBy(t => t.Prioridad))
{
    Console.WriteLine($"[{t.Prioridad}] {t.Nombre}");
}