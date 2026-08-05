
using ECommerce.Api.Middlewares;

namespace ECommerce.Api.DependencyInjection
{
    public static class DependencyInjection
    {
        private static IServiceCollection Initialize(this IServiceCollection services)
        {
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            
            return services;
        }

        private static IServiceCollection AddExceptionHandlers(this IServiceCollection services)
        {
            services.AddExceptionHandler<GlobalExceptionHandler>();

            services.AddProblemDetails();

            return services;
        }

        private static IServiceCollection AddLoggingServices(this IServiceCollection services)
        {
            services.AddLogging(config =>
            {
                config.AddDebug();
            });

            return services;
        }

        public static IServiceCollection AddApiServices(this IServiceCollection services)
        {
            services.Initialize();
            services.AddExceptionHandlers();
            services.AddLoggingServices();

            return services;
        }
    }
}