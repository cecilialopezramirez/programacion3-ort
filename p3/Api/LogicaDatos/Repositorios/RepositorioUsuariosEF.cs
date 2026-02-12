using LogicaNegocio.Dominio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaDatos.Repositorios
{
    public class RepositorioUsuariosEF : IRepositorioUsuarios
    {
        public LibreriaContext Contexto { get; set; }

        public RepositorioUsuariosEF(LibreriaContext ctx)
        {
            Contexto = ctx;
        }
        public void Add(Usuario obj)
        {
            obj.EsValido();
            Contexto.Usuarios.Add(obj);
            Contexto.SaveChanges();
        }

        public List<Usuario> FindAll()
        {
            return Contexto.Usuarios.ToList();
        }

        public List<Usuario> FindUsuarios()
        {
            return Contexto.Usuarios.Where(us => us.EsAdmin == false).ToList();
            
        }

        public Usuario FindById(int id)
        {
            return Contexto.Usuarios.Where(t => t.Id == id).SingleOrDefault();
        }

        public Usuario FindByEmailyClave(string email,string clave)
        {
            if (email != null || clave != null)
            {
                var us = Contexto.Usuarios.Where(t => t.Email == email && t.Contraseña == clave).SingleOrDefault();
                return us;
            }
            else
            {
                throw new Exception("La contraseña es incorrecta o ese usuario no existe");
            }
        }

        public void Remove(int id)
        {
            Usuario aBorrar = Contexto.Usuarios.Find(id);
            if (aBorrar != null)
            {
                aBorrar.EsValido();
                Contexto.Usuarios.Remove(aBorrar);
                Contexto.SaveChanges();
            }
            else
            {
                throw new Exception("El usuario con id" + id + "No existe");
            }
        }
        public Usuario? FindByEmail(string email)
        {
            if (string.IsNullOrEmpty(email)) throw new Exception("El email no puede ser vacio");
            return Contexto.Usuarios.Where(u => u.Email == email).SingleOrDefault();
        }
        public void Update(Usuario obj)
        {
            obj.EsValido();
            Contexto.Usuarios.Update(obj);
            Contexto.SaveChanges();
        }

       
    }
}
