using DTOs;
using LogicaNegocio.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.InterfacesCasosDeUso
{
    public interface ICUBuscarMovPorArticuloyTipo
    {

        List<MovimientoDTO> FiltrarPorArticuloyTipo(int idArticulo, int idTipoMov);
    }
}
