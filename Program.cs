using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MIAPI.UTN._001.Data;

namespace MIAPI.UTN._001
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            //////builder.Services.AddDbContext<MIAPIUTN_001Context>(options =>
            //////    options.UseNpgsql(builder.Configuration.GetConnectionString("MIAPIUTN_001Context") ?? throw new InvalidOperationException("Connection string 'MIAPIUTN_001Context' not found."))); 
            //options.UseMySql(builder.Configuration.GetConnectionString("MariaDB"), new MySqlServerVersion(new Version(12, 2, 2))
            //new MySqlServerVersion(new Version(8, 0, 23))
            //////////////////builder.Services.AddDbContext<MIAPIUTN_001Context>(options =>

            //////////////////    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"))

            //////////////////);
            ///
            builder.Services.AddDbContext<MIAPIUTN_001Context>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("MIAPIUTN_001Context")
            ?? throw new InvalidOperationException("Connection string 'MIAPIUTN_001Context' not found."))
            );




            //var builder = WebApplication.CreateBuilder(args);
            //builder.Services.AddDbContext<MIAPIUTN_001Context>(options =>
            //    options.UseNpgsql(builder.Configuration.GetConnectionString("MIAPIUTN_001Context") ?? throw new InvalidOperationException("Connection string 'MIAPIUTN_001Context' not found.")));

            // Add services to the container.

            builder.Services.AddControllers()
                .AddNewtonsoftJson(options =>
                options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
                );// NUEVA LINES 18,19,20
                
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();//nueva dependencia
            builder.Services.AddSwaggerGen();// nueva dependencia

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                //app.MapOpenApi(); la comentmos por este mapeo es un remplazo asico del swagger
                app.UseSwagger();// para que use el swagger
                app.UseSwaggerUI();// para que use la interfaz grafica del shagger siempre en modo desarollo
                // no es recomendable que se pueda ver de forma publica
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
