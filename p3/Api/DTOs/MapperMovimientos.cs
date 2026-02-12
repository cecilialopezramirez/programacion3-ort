using LogicaNegocio.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class MapperMovimientos
    {
        public static MovimientoDTO ToMovimientoDTO(Movimiento movimiento)
        {
            MovimientoDTO tm = new MovimientoDTO()
            {
                Id = movimiento.Id,
                FechaYHora = movimiento.FechaYHora,
                IdArticulo = movimiento.Articulo.Id,
                IdTipoMovimiento = movimiento.TipoMovimiento.Id,
                EmailUsuario = movimiento.Usuario.Email,
                CantidadUnidades = movimiento.CantidadUnidades
            };
            return tm;
        }
        
        public static Movimiento ToMovimiento(MovimientoDTO movimientoDTO)
        {
            Movimiento tm = new Movimiento()
            {
                Id = movimientoDTO.Id,
                FechaYHora = movimientoDTO.FechaYHora,               
                CantidadUnidades = movimientoDTO.CantidadUnidades
            };
            return tm;
        }
        public static List<MovimientoDTO> ToListDto(List<Movimiento> movimientos)
        {
            return movimientos.Select(movimiento => new MovimientoDTO()
            {
                Id = movimiento.Id,
                FechaYHora = movimiento.FechaYHora,
                IdArticulo = movimiento.Articulo.Id,
                IdTipoMovimiento = movimiento.TipoMovimiento.Id,
                EmailUsuario = movimiento.Usuario.Email,
                CantidadUnidades = movimiento.CantidadUnidades,
                NombreArticulo = movimiento.Articulo.Nombre,
                TipoMovimiento=movimiento.TipoMovimiento.Nombre
            })
            .ToList();
        }       
    }
}
