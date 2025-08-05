using Ayuda.src.modules.torneos.entities;
using Ayuda.src.Shared.Helpers;

internal class Program
{
    private static void Main(string[] args)
    {
        var context = DbContextFactory.Create();
        var torneos = context.Torneo;
        foreach (var item in torneos)
        {
            Console.WriteLine($"Torneo: {item.Nombre}, Capacidad: {item.Capacidad}, Fecha Inicio: {item.FechaInicio}, Fecha Fin: {item.FechaFin}");
        }
        var nuevotorneo = new Torneo
        {
            Nombre = "Torneo de Prueba",
            Capacidad = 16,
            FechaInicio = DateTime.Now,
            FechaFin = DateTime.Now.AddMonths(1)
        };
        context.Torneo.Add(nuevotorneo);
        context.SaveChanges();
        foreach (var item in torneos)
        {
            Console.WriteLine($"Torneo: {item.Nombre}, Capacidad: {item.Capacidad}, Fecha Inicio: {item.FechaInicio}, Fecha Fin: {item.FechaFin}");
        }
        var torneoeditar = context.Torneo.FirstOrDefault(t => t.Id == 9);
        torneoeditar.Nombre = "Torneo Editado" ?? "Torneo Desconocido";
        torneoeditar.Capacidad = 20;
        context.SaveChanges();
        context.Torneo.Remove(torneoeditar);
        context.SaveChanges();
    }
}