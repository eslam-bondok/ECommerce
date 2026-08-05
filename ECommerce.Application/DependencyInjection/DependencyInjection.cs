using ECommerce.Application.Features.Categories.AddNewCategory;
using ECommerce.Application.Features.Categories.UpdateCategory;
using ECommerce.Application.Features.Customers.AddNewCustomer;
using ECommerce.Application.Features.Customers.UpdateCustomer;
using ECommerce.Application.Features.Products.AddNewProduct;
using ECommerce.Application.Features.Products.UpdateProduct;
using ECommerce.Application.ShoppingCart.Cart_Item;
using ECommerce.Application.ValidationBehavior;
using ECommerce.Domain.Entities;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ECommerce.Application.Authentication.JwtOptions;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace ECommerce.Application.DependencyInjection
{
    public static class DependencyInjection
    {
        private static IServiceCollection AddMappings(this IServiceCollection services)
        {
            services.AddAutoMapper(config =>
            {
                #region Category Mapping
                config.CreateMap<UpdateCategoryCommand, CategoryDetails>()
                .ForMember(d => d.Name, options => options.MapFrom(s => s.NewCategoryName));

                config.CreateMap<AddNewCategoryCommand, CategoryDetails>()
                .ForMember(d => d.Name, options => options.MapFrom(s => s.CategoryName));
                #endregion

                #region Customer Mapping
                config.CreateMap<AddNewCustomerCommand, UserDetails>();

                config.CreateMap<AddNewCustomerCommand, CustomerDetails>()
                .ForMember(d => d.DateOfBirth, options => options.MapFrom(s => DateTime.Parse(s.DateOfBirth)));

                config.CreateMap<UpdateCustomerCommand, UserDetails>();

                config.CreateMap<UpdateCustomerCommand, CustomerDetails>();
                #endregion

                #region Product Mapping
                config.CreateMap<AddNewProductCommand, ProductDetails>();

                config.CreateMap<UpdateProductCommand, ProductDetails>();
                #endregion

                #region CartItem Mapping
                config.CreateMap<CartItem, CartItemDto>()
                .ForMember(dto => dto.ProductId, options => options.MapFrom(cartItem => cartItem.Product.ProductId))
                .ForMember(dto => dto.ProductName, options => options.MapFrom(cartItem => cartItem.Product.Name))
                .ForMember(dto => dto.Quantity, options => options.MapFrom(cartItem => cartItem.Quantity))
                .ForMember(dto => dto.UnitPrice, options => options.MapFrom(cartItem => cartItem.UnitPrice));
                #endregion
            });

            return services;
        }

        private static IServiceCollection AddMediatR(this IServiceCollection services)
        {
            services.AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);

                config.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            return services;
        }

        private static IServiceCollection AddValidators(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

            return services;
        }

        private static IServiceCollection AddRedis(this IServiceCollection services)
        {
            services.AddSingleton<IConnectionMultiplexer>(serviceProdvider =>
            {
                var configuration = serviceProdvider.GetRequiredService<IConfiguration>();

                var redisConnectionString = configuration["ConnectionStrings:RedisConnectionString"];

                return ConnectionMultiplexer.Connect(redisConnectionString);
            });

            services.AddScoped<IDatabaseAsync>(serviceProvider =>
            {
                var connectionMultiplexer = serviceProvider.GetRequiredService<IConnectionMultiplexer>();

                return connectionMultiplexer.GetDatabase();
            });

            return services;
        }

        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
        {
            var jwtOptionsConfigurationSection = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("JwtOptions");

            services.Configure<JwtOptions>(jwtOptionsConfigurationSection);

            var jwtOptions = jwtOptionsConfigurationSection.Get<JwtOptions>();

            services.AddAuthentication().AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.SaveToken = true;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey))
                };
            });

            return services;
        }

        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddMediatR();

            services.AddValidators();

            services.AddMappings();

            services.AddRedis();

            services.AddJwtAuthentication();

            return services;
        }
    }
}