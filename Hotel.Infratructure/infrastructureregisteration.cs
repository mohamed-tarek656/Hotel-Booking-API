using Hotel.core.Interfaces;
using Hotel.Infratructure.Data;
using Hotel.Infratructure.Repositories;
using Hotel.Infratructure.Services;
using Hotel.Infratructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Infratructure
{
    public static class infrastructureregisteration
    {
        public static IServiceCollection InfrastrctureConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            //services.AddScoped<IcategoryRepository, CategoryRepository>();
            //services.AddScoped<IproductRepository, ProductRepository>();
            //services.AddScoped<IphotoRepository, PhotoRepository>();

            // this is too much solution is iunitofwork is interface and implemet repository and contain all of this 
            //services.AddScoped(typeof(IgenericRepository<>), typeof(GenericRepository<>));
            //services.AddScoped<IcategoryRepository, CategoryRepository>();
            //services.AddScoped<IproductRepository, ProductRepository>();
            //services.AddScoped<IphotoRepository, PhotoRepository>();
            services.AddScoped<IunotofWork, UnitofWork>();
            services.Configure<EmailSettings>(configuration.GetSection("Email"));
            services.AddScoped<IEmailService, EmailService>();
            //apply appdbcontext after but connection string in json 
            services.AddDbContext<AppDbContext>(op =>
            {
                op.UseSqlServer(configuration.GetConnectionString("Hotel"));
            });

            return services;
        }
    }
}
