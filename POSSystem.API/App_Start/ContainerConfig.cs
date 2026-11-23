using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using POSSystem.Domain.Data;
using POSSystem.Domain.MappingProfile;
using POSSystem.Domain.Repositories;
using POSSystem.Domain.Services;
using System;

namespace POSSystem.API.App_Start {
    public class ContainerConfig {
        public static void RegisterContainer(IServiceCollection services, IConfiguration configuration) {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString)) {
                throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");
            }
            services.AddDbContext<PosDbContext>(options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
            // AutoMapper Configuration
            services.AddSingleton(provider => {
                var loggerFactory = provider.GetRequiredService<ILoggerFactory>();
                return new MapperConfiguration(cfg => {
                        cfg.AddProfile<MappingProfile>();
                    },
                    loggerFactory);
            });

            // AutoMapper
            services.AddSingleton<IMapper>(provider => provider
                    .GetRequiredService<MapperConfiguration>()
                    .CreateMapper());

            // Register additional repositories and services here.
            services.AddScoped<IUserRepo, UserRepo>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IProductCategoryRepo, ProductCategoryRepo>();
            services.AddScoped<IProductCategoryService, ProductCategtoryService>();
            services.AddScoped<IUnitOfMeasureRepo, UnitOfMeasureRepo>();
            services.AddScoped<IUnitOfMeasureService, UnitOfMeasureService>();
            services.AddScoped<IWarehouseListService, WarehouseListService>();
            services.AddScoped<IWarehouseListRepo , WarehouseListRepo>();
            services.AddTransient<IProductRepo, ProductRepo>();
            services.AddTransient<IProductService, ProductService>();
            services.AddTransient<ICustomerRepo, CustomerRepo>();
            services.AddTransient<ICustomerService, CustomerService>();
            services.AddTransient<ISupplierRepo, SupplierRepo>();
            services.AddTransient<ISupplierService, SupplierService>();
            services.AddTransient<IWarehouseItemDetailRepo, WarehouseItemDetailRepo>();
            services.AddTransient<IWarehouseItemService, WarehouseItemService>();
        }
    }
}
