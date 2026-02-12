using LogicaNegocio.ExprecionesPropias;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LogicaNegocio.Dominio
{
    public class Pedido
    {
        public int Id { get; set; }
        public DateTime FechaPedido {  get; set; }
        public Cliente Cliente { get; set; }
        public DateTime FechaEntrega { get; set; }
        public List<Linea> Lineas { get; set; }=new List<Linea>();

        static double IVA = 0.20;
        public bool EsExpress { get; set; }
        public double IVAHistorial { get; set; }

        public bool Anulado { get; set; }


        public Pedido() {
            FechaPedido = DateTime.Now;
            IVAHistorial = IVA;
            Anulado = false;
        }


        public Pedido(Cliente cliente, DateTime fechaEntrega, bool esExpress)
        {
            FechaPedido = DateTime.Now;
            Cliente = cliente;
            FechaEntrega = fechaEntrega;
            EsExpress = esExpress;
            IVAHistorial = IVA;
            Anulado = false;
        }

        public double CalcularTotal()
        {
            double contador = 0;
            foreach (var linea in Lineas)
            {
                contador += linea.PrecioTotalLinea();
            }

           
            DateTime fechaActual = DateTime.Now.Date;

            if (EsExpress)
            {
                if (FechaEntrega.Date == fechaActual)
                {
                    contador += contador * 0.15;
                }
                else
                {
                    contador += contador * 0.10;
                }
            }
            else
            {
                if (Cliente != null && Cliente.Distancia >= 100)
                {
                    contador += contador * 0.05;
                }
            }

            return contador += contador * IVAHistorial;
        }


        public void EsValido()
        {
            if (Cliente == null)
                throw new DatosInvalidosException("El cliente es obligatorio");
            if (EsExpress)
            {
                if (FechaEntrega > DateTime.Now.AddDays(5) && FechaEntrega < DateTime.Now)
                throw new DatosInvalidosException("La fecha de entrega en expres teiene que ser mayor a 5 dias a partir de hoy");
            } else
            {
                if (FechaEntrega > DateTime.Now.AddDays(7) && FechaEntrega < DateTime.Now)
                    throw new DatosInvalidosException("La fecha de entrega común teiene que ser mayor a hoy y apartir de 7 días "); 

            }
            
        }
        public void AgregarLinea(Articulo a,int Cantidad) {
            Linea l = new Linea(a, Cantidad);
            Lineas.Add(l);
        }
      
        public void AgregarCliente(Cliente c)
        {
            if (c == null)
                throw new DatosInvalidosException("Cliente tiene que existir");
            Cliente = c;
        }
    }
}
