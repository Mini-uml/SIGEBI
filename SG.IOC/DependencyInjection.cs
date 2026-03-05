using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SGA.Domain.Repository;
using SGA.Persistence;
using SGA.Persistence.Interfaces;
using SGA.Persistence.Repository;
using SGA.Persistence.Repository.Auditorias;
using SGA.Persistence.Repository.Bibliotecarios;
using SGA.Persistence.Repository.Categorias;
using SGA.Persistence.Repository.Docentes;
using SGA.Persistence.Repository.Estudiantes;
using SGA.Persistence.Repository.Notificaciones;
using SGA.Persistence.Repository.Penalizaciones;
using SGA.Persistence.Repository.Prestamos;
using SGA.Persistence.Repository.Reservas;
using SGA.Persistence.Repository.Users;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ILibroRepository, LibroRepository>();
        services.AddScoped<IEstudianteRepository, EstudianteRepository>();
        services.AddScoped<IReservaRepository, ReservaRepository>();
        services.AddScoped<IPenalizacionRepository, PenalizacionRepository>();
        services.AddScoped<IPrestamoRepository, PrestamoRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAuditoriaRepository, AuditoriaRepository>();
        services.AddScoped<IDocenteRepository, DocenteRepository>();
        services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        services.AddScoped<IBibliotecarioRepository, BibliotecarioRepository>();
        services.AddScoped<INotificacionRepository, NotificacionRepository>();
        services.AddScoped<IParametroSistemaRepository, ParametroSistemaRepository>();
        return services;
    }
}

