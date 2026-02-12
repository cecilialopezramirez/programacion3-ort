using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class MovimientoResumenDTO
    {
        public int Anio {  get; set; }
        public List<MovimientosPorTipoDTO> Movimientos { get; set; }
        public int? Total { get; set; }
    }
}
