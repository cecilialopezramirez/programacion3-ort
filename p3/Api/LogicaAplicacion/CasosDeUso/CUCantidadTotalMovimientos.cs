using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso
{
    public class CUCantidadTotalMovimientos : ICUCantidadTotalMovimientos
    {
        public IRepositorioMovimientos Repo { get; set; }
        public CUCantidadTotalMovimientos(IRepositorioMovimientos repo)
        {
            Repo = repo;
        }
        public int CantidadTotalMovimientos()
        {
            return Repo.ObtenerTotalMov();
        }
    }
}
