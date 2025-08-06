using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ayuda.src.modules.Jugador.domain.entities
{
    public class Jugador
    {
        public int Id { get; set; }
        public string? Position { get; set; }
        public int Dorsal { get; set; }
        public decimal Precio { get; set; }
        
    }
}