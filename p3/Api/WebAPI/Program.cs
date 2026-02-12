
using DTOs;
using LogicaAplicacion.CasosDeUso;
using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaDatos.Repositorios;
using LogicaNegocio.Dominio;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddScoped<ICUListar<ArticuloListarDTO>, CUListarArticuloDTO>();
            builder.Services.AddScoped<ICUListarPedidosAnulados, CUListarPedidosAnulados>();
            builder.Services.AddScoped<ICUListar<TipoMovimientoDTO>, CUListarTiposMovimientos>();
            builder.Services.AddScoped<ICUBuscarPorId<TipoMovimientoDTO>, CUBuscarTipoMovimientoPorId>();
            builder.Services.AddScoped<ICUAlta<TipoMovimientoDTO>, CUAltaTipoMovimiento>();
            builder.Services.AddScoped<ICUBaja<TipoMovimientoDTO>, CUBajaTipoMovimiento>();
            builder.Services.AddScoped<ICUModificar<TipoMovimientoDTO>, CUModificarTipoMovimiento>();
            builder.Services.AddScoped<ICUAlta<MovimientoDTO>, CUAltaMovimiento>();
            builder.Services.AddScoped<ICUAlta<MovimientoDTO>, CUAltaMovimiento>();
            builder.Services.AddScoped<ICUBuscarPorEmail , CUBuscarUsuarioPorEmail>();
            builder.Services.AddScoped<ICUBuscarPorId<Articulo>, CUBuscarArticuloPorId>();
            builder.Services.AddScoped<ICUBuscarPorId<MovimientoDTO>, CUBuscarMovimientoPorId>();
            builder.Services.AddScoped<ICUBuscarPorEmailyClave, CUUsuarioLogin>();
            builder.Services.AddScoped<ICUListar<MovimientoDTO>, CUListarMovimientos>();
            builder.Services.AddScoped<ICUBuscarMovPorArticuloyTipo, CUBuscarMovPorArticuloyTipo > ();
            builder.Services.AddScoped<ICUBuscarMovPorFecha, CUBuscarMovPorFecha>();            
            builder.Services.AddScoped<ICUListarPorAnioYTipo, CUListarPorAnioYTipo>();
            builder.Services.AddScoped<ICUListarMovimientosResumen, CUListarMovimientosResumen>();            
            builder.Services.AddScoped<ICUCantidadTotalMovimientos, CUCantidadTotalMovimientos>();
            builder.Services.AddScoped<ICUMovAMostrarPorPagina, CUMovAMostrarPorPagina>();
            builder.Services.AddScoped<IRepositorioArticulos, RepositorioArticulosEF>();
            builder.Services.AddScoped<IRepositorioPedidos, RepositorioPedidosEF>();
            builder.Services.AddScoped<IRepositorioUsuarios, RepositorioUsuariosEF>();
            builder.Services.AddScoped<IRepositorioTiposMovimientos, RepositorioTiposMovimientos>();
            builder.Services.AddScoped<IRepositorioMovimientos, RepositorioMovimientos>();
            builder.Services.AddScoped<IRepositorioParametros, RepositorioParametros>();

            string strCon = builder.Configuration.GetConnectionString("MiConexion");
            builder.Services.AddDbContext<LibreriaContext>(options => options.UseSqlServer(strCon));

            var claveSecreta = "ZWRpw6fDo28gZW0gY29tcHV0YWRvcmE=";
            builder.Services.AddAuthentication(aut => {
                aut.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                aut.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(aut => {
                aut.RequireHttpsMetadata = false;
                aut.SaveToken = true;
                aut.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(claveSecreta)),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();


            app.MapControllers();

            app.Run();

            

        }
    }
}
