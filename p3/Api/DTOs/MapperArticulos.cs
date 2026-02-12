using LogicaNegocio.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
   public class MapperArticulos
    {
        public static List<ArticuloListarDTO> ToListDtoSimple(List<Articulo> articulo)
        {
            return articulo.Select(a => new ArticuloListarDTO()
            {
                Id = a.Id,
                Nombre = a.Nombre,
                Descripcion = a.Descripcion,
                Codigo = a.Codigo,
                Precio = a.Precio,
                Stock = a.Stock
            })
            .ToList();
        }
    }
}
