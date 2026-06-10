using System;
using System.Collections.Generic;
using FluentValidation;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using usuario.api.Application.Validators;
using usuario.api.Domain.Interfaces;
using usuario.api.Domain.Repositories;
using usuario.api.Infra.Data;
using usuario.api.Infra.Repositories;
using usuario.api.Infra.Security;

namespace usuario.api.tests.Configurations
{
    public class InMemoryBaseFixture : IDisposable
    {
        private readonly SqliteConnection _connection;
        public AppDbContext DbContext { get; }
        private readonly IServiceProvider _serviceProvider;

        public InMemoryBaseFixture()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            DbContext = new AppDbContext(options);
            DbContext.Database.EnsureCreated();

            var services = new ServiceCollection();
            services.AddSingleton(DbContext);

            var testJwtSettings = new Dictionary<string, string?>
            {
                { "JwtSettings:Secret", "SuperSecretKeyForTesting purposesThatIsLongEnoughToAvoidSignatureValidationFailures123!" },
                { "JwtSettings:Issuer", "lojinha-do-ze-api-tests" },
                { "JwtSettings:Audience", "lojinha-do-ze-app-tests" },
                { "JwtSettings:ExpirationInMinutes", "60" }
            };

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(testJwtSettings)
                .Build();

            services.AddSingleton<IConfiguration>(configuration);
            var passwordHasher = new BCryptPasswordHasher();
            services.AddSingleton<IPasswordHasher>(passwordHasher);
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<usuario.api.Application.UseCases.Registro.IRegistrarUsuarioUseCase, usuario.api.Application.UseCases.Registro.RegistrarUsuarioUseCase>();
            services.AddScoped<usuario.api.Application.UseCases.Login.ILoginUseCase, usuario.api.Application.UseCases.Login.LoginUseCase>();
            services.AddValidatorsFromAssemblyContaining<RegistrarUsuarioRequestValidator>();

            _serviceProvider = services.BuildServiceProvider();

            DbContext.AddRange(DadosFixture.GerarLista_UsuarioEntity(passwordHasher));
            DbContext.SaveChanges();
        }

        public T GetService<T>() where T : notnull
        {
            return _serviceProvider.GetRequiredService<T>();
        }

        public void Dispose()
        {
            DbContext.Dispose();
            _connection.Close();
            _connection.Dispose();
        }
    }
}
