using LogicaNegocio.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class MovimientoDTO
    {
        public int Id { get; set; }
        public DateTime FechaYHora { get; set; }
        public int IdArticulo { get; set; }
        public int IdTipoMovimiento { get; set; }
        public string EmailUsuario { get; set; }
        public int CantidadUnidades { get; set; }
        public string? NombreArticulo { get; set; }
        public string? TipoMovimiento { get; set; }
    }
}
