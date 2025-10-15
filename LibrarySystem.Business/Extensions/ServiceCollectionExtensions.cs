using System;
using AutoMapper;
using LibrarySystem.Business.Mappings;
using LibrarySystem.Business.Services;
using LibrarySystem.Business.Interfaces;
using LibrarySystem.Data;
using LibrarySystem.Data.Interfaces;
using LibrarySystem.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace LibrarySystem.Business.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));

            // Register AutoMapper using configuration action
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<AutoMapperProfile>();
            });

            // Register repositories
            services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();
            services.AddScoped<IBookRepository, BookRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IBorrowingRepository, BorrowingRepository>();

            // Register services
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IBorrowingService, BorrowingService>();

            return services;
        }
    }
}