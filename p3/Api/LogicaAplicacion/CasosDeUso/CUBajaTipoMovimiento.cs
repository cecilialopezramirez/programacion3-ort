using DTOs;
using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaNegocio.Dominio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso
{
    public class CUBajaTipoMovimiento: ICUBaja<TipoMovimientoDTO>
    {
 
        public IRepositorioTiposMovimientos Repo { get; set; }
        public IRepositorioMovimientos Repomov { get; set; }
        public CUBajaTipoMovimiento(IRepositorioTiposMovimientos repo,IRepositorioMovimientos repomov)
        {
            Repo = repo;
            Repomov = repomov;
        }

        public void Baja(int id)
        {
           
            TipoMovimiento tipoMov= Repo.FindById(id);

            if (Repomov.SeUsaTipoMov(tipoMov)){
                throw new Exception("No se puede eliminar porque esta en uso");
            }
            Repo.Remove(id);
        }
    }
}
