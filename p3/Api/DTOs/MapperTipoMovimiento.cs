using LogicaNegocio.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class MapperTipoMovimiento
    {
        public static TipoMovimientoDTO ToTipoMovimientoDTO(TipoMovimiento tipoMovimiento) {
            TipoMovimientoDTO tm = new TipoMovimientoDTO()
            { 
                Id = tipoMovimiento.Id,
                Nombre = tipoMovimiento.Nombre,    
                EsAumento = tipoMovimiento.EsAumento
            };
            return tm;
        }
        public static TipoMovimiento ToTipoMovimiento(TipoMovimientoDTO tipoMovimientoDTO)
        {
            TipoMovimiento tm = new TipoMovimiento()
            {
                Id = tipoMovimientoDTO.Id,
                Nombre = tipoMovimientoDTO.Nombre,
                EsAumento = tipoMovimientoDTO.EsAumento
            };
            return tm;
        }
        public static List<TipoMovimientoDTO> ToListDto(List<TipoMovimiento> tipoMovimientos)
        {
            return tipoMovimientos.Select(tipoMovimiento => new TipoMovimientoDTO()
            {
                Id = tipoMovimiento.Id,
                Nombre = tipoMovimiento.Nombre,
                EsAumento = tipoMovimiento.EsAumento
            })
            .ToList();
        }
    }
}
