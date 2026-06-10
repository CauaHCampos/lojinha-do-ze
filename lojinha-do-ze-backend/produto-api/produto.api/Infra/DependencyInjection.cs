using System;
using FluentValidation;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using produto.api.Application.Events;
using produto.api.Application.UseCases.Produto;
using produto.api.Application.Validators;
using produto.api.Domain.Repositories;
using produto.api.Infra.Data;
using produto.api.Infra.Repositories;

namespace produto.api.Infra
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("lojinhadoze") 
                ?? configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));

            return services;
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IProdutoRepository, ProdutoRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }

        public static IServiceCollection AddSecurity(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSecret = configuration["JwtSettings:Secret"]
                ?? throw new InvalidOperationException("JWT Secret Key não configurada.");
            var key = System.Text.Encoding.ASCII.GetBytes(jwtSecret);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = configuration["JwtSettings:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = configuration["JwtSettings:Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

            services.AddAuthorization();
            return services;
        }

        public static IServiceCollection AddUseCases(this IServiceCollection services)
        {
            services.AddScoped<ICriarProdutoUseCase, CriarProdutoUseCase>();
            services.AddScoped<IBaixarEstoqueUseCase, BaixarEstoqueUseCase>();
            services.AddScoped<IObterProdutosHomeUseCase, ObterProdutosHomeUseCase>();
            services.AddValidatorsFromAssemblyContaining<CriarProdutoRequestValidator>();

            return services;
        }

        public static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMassTransit(x =>
            {
                x.AddConsumer<PagamentoRealizadoEventConsumer>();

                x.UsingRabbitMq((context, cfg) =>
                {
                    // Se estiver no Aspire, a ConnectionString do RabbitMQ virá em "rabbitmq" ou "ConnectionStrings:rabbitmq"
                    var aspireConnectionString = configuration.GetConnectionString("rabbitmq");
                    if (!string.IsNullOrEmpty(aspireConnectionString))
                    {
                        cfg.Host(new Uri(aspireConnectionString));
                    }
                    else
                    {
                        var host = configuration["RabbitMqSettings:Host"] ?? "localhost";
                        var user = configuration["RabbitMqSettings:Username"] ?? "guest";
                        var pass = configuration["RabbitMqSettings:Password"] ?? "guest";

                        cfg.Host(host, "/", h =>
                        {
                            h.Username(user);
                            h.Password(pass);
                        });
                    }

                    cfg.ConfigureEndpoints(context);
                });
            });

            return services;
        }
    }
}
