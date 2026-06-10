using ExamenApiConciertos.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace ExamenApiConciertos;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container
    public void ConfigureServices(IServiceCollection services)
    {
        // 1. Configuramos la cadena de conexión y el DbContext
        string connectionString = Configuration.GetConnectionString("SqlServer");
        services.AddDbContext<ConciertosContext>(options =>
            options.UseSqlServer(connectionString)
        );

        services.AddControllers();

        // 2. Registramos los servicios necesarios para OpenAPI
        services.AddEndpointsApiExplorer();
        services.AddOpenApi();
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();

            // 3. Exponemos el documento JSON nativo
            endpoints.MapOpenApi();

            // 4. Mapeamos la interfaz visual de Scalar
            endpoints.MapScalarApiReference();

            // 5. Redirigimos la ruta base ("/") a Scalar en lugar del mensaje por defecto
            endpoints.MapGet("/", context =>
            {
                context.Response.Redirect("Prod/scalar");
                return Task.CompletedTask;
            });
        });
    }
}