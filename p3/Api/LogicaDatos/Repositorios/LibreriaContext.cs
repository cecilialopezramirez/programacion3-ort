using LogicaNegocio.Dominio;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaDatos.Repositorios
{
    public class LibreriaContext : DbContext
    {
        public DbSet<Articulo> Articulos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<TipoMovimiento> TiposMovimientos { get; set; }
        public DbSet<Parametro> Parametros { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }
        public DbSet<Linea> Lineas { get; set; }
        public LibreriaContext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //ACÁ ES DONDE AGREGARÍAMOS NUESTRO CÓDIGO FLUENT API 

            //COSAS COMO ESTA LAS PODEMOS HACER CON DATA ANNOTATIONS
            //modelBuilder.Entity<Autor>().ToTable("Authors");

            //COSAS COMO ESTA, SOLAMENTE CON FLUENT API
            //modelBuilder.Entity<Publicacion>().UseTpcMappingStrategy();
            //modelBuilder.Entity<Publicacion>().HasMany(pub => pub.Autores).WithMany();
            //modelBuilder.Entity<Autor>().OwnsOne(au => au.Nombre);

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            //AHORA LO CONFIGURAMOS A NIVEL DE PROGRAM
            //optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLOCALDB; Initial Catalog=LibreriaN3G_2024; Integrated Security=SSPI;");
        }

        internal void SavesChanges()
        {
            throw new NotImplementedException();
        }
    }
}
