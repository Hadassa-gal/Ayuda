using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ayuda.src.modules.Transferencia.entities
{
    public class Transferencia
    {
        public int Id { get; set; }
        public int JugadorId { get; set; }
        public int EquipoOrigenId { get; set; }
        public int EquipoDestinoId { get; set; }
        public string? Tipo { get; set; }
        public decimal Precio { get; set; }
        public DateTime Fecha { get; set; }
    }
}