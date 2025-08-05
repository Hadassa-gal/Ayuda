using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ayuda.src.modules.Persona.domain.entities
{
    public class Persona
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public int Edad { get; set; }
        public string? Pais { get; set; }
        public string? Email { get; set; }
        public string? Telefono { get; set; }
    }
}