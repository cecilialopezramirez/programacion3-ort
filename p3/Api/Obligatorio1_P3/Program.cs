using LogicaAplicacion.CasosDeUso;
using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaDatos.Repositorios;
using LogicaNegocio.Dominio;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Session;
using DTOs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllersWithViews();
builder.Services.AddSession();


builder.Services.AddScoped<ICUBuscarPorEmailyClave, CUUsuarioLogin>();
builder.Services.AddScoped<ICUListar<Usuario>, CUListarUsuarios>();
builder.Services.AddScoped<ICUAlta<Usuario>, CUAltaUsuario>();
builder.Services.AddScoped<ICUBuscarPorId<Usuario>, CUBuscarUsuarioPorId>();
builder.Services.AddScoped<ICUModificar<Usuario>, CUModificacionUsuario>();
builder.Services.AddScoped<ICUBaja<Usuario>, CUBajaUsuario>();
builder.Services.AddScoped<ICUBuscarPorTexto, CUBuscarClientesPorTexto>();
builder.Services.AddScoped<ICUListar<Cliente>, CUListarClientes>();
builder.Services.AddScoped<ICUAlta<Articulo>, CUAltaArticulo>();
builder.Services.AddScoped<ICUListar<Articulo>, CUListarArticulos>();
builder.Services.AddScoped<ICUBuscarPorId<Articulo>, CUBuscarArticuloPorId>();
builder.Services.AddScoped<ICUAlta<Pedido>, CUAltaPedido>();
builder.Services.AddScoped<ICUListar<Pedido>, CUListarPedidos>();
builder.Services.AddScoped<ICUBuscarPorId<Cliente>, CUBuscarClientePorId>();
builder.Services.AddScoped<ICUBuscarPorId<Pedido>, CUBuscarPedidoPorId>();
builder.Services.AddScoped<ICUModificar<Pedido>, CUModificarPedido>();
builder.Services.AddScoped<ICUBuscarPorFecha, CUBuscarPedidoPorFecha>();
builder.Services.AddScoped<ICUBaja<Pedido>, CUBajaPedido>();

builder.Services.AddScoped<IRepositorioArticulos, RepositorioArticulosEF>();
builder.Services.AddScoped<IRepositorioClientes, RepositorioClientesEF>();
builder.Services.AddScoped<IRepositorioPedidos, RepositorioPedidosEF>();
builder.Services.AddScoped<IRepositorioUsuarios, RepositorioUsuariosEF>();


string strCon = builder.Configuration.GetConnectionString("MiConexion");

builder.Services.AddDbContext<LibreriaContext>(options => options.UseSqlServer(strCon));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
