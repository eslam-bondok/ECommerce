using ECommerce.Application.ShoppingCart.IShoppingCartService;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Infrastructure.AppDBContext;
using ECommerce.Infrastructure.Interceptors;
using ECommerce.Infrastructure.Repositories;
using ECommerce.Infrastructure.ShoppingCart_Service;
using ECommerce.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Infrastructure.DependencyInjection
{
    public static class DependencyInjection
    {
        private static IServiceCollection AddDbContext(this IServiceCollection services)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                var constr = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings:DatabaseConnectionString").Value;

                options.UseSqlServer(constr);

                options.AddInterceptors(new SoftDeleteInterceptor());
            });

            return services;
        }

        private static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();

            return services;
        }

        private static IServiceCollection AddUnitOfWork(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();

            return services;
        }

        private static IServiceCollection AddShoppingCartService(this IServiceCollection services)
        {
            services.AddScoped<IShoppingCartService, ShoppingCartService>();

            return services;
        }

        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddDbContext();
            services.AddRepositories();
            services.AddUnitOfWork();
            services.AddShoppingCartService();

            return services;
        }
    }
}
