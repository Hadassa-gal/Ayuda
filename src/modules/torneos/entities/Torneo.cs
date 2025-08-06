namespace Ayuda.src.modules.torneos.entities
{
    public class Torneo
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public int Capacidad { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }
}