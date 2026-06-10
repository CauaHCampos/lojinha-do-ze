using System;
using FluentValidation;
using MassTransit;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using pedido.api.Application.UseCases.Pedido;
using pedido.api.Application.Validators;
using pedido.api.Domain.Repositories;
using pedido.api.Infra.Data;
using pedido.api.Infra.Repositories;

namespace pedido.api.tests.Configurations
{
    public class InMemoryBaseFixture : IDisposable
    {
        private readonly SqliteConnection _connection;
        public AppDbContext DbContext { get; }
        private readonly IServiceProvider _serviceProvider;
        public IPublishEndpoint PublishEndpointMock { get; }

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
            services.AddLogging();
            services.AddSingleton(DbContext);

            var configuration = new ConfigurationBuilder().Build();
            services.AddSingleton<IConfiguration>(configuration);

            PublishEndpointMock = Substitute.For<IPublishEndpoint>();
            services.AddSingleton(PublishEndpointMock);

            var userContextMock = Substitute.For<pedido.api.Domain.Interfaces.IUserContext>();
            userContextMock.ObterUsuarioId().Returns(1);
            services.AddSingleton(userContextMock);

            services.AddScoped<IPedidoRepository, PedidoRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ICriarPedidoUseCase, CriarPedidoUseCase>();
            services.AddScoped<IAtualizarStatusPedidoUseCase, AtualizarStatusPedidoUseCase>();
            services.AddValidatorsFromAssemblyContaining<CriarPedidoRequestValidator>();

            _serviceProvider = services.BuildServiceProvider();

            // Populate seed data
            DbContext.AddRange(DadosFixture.GerarLista_PedidoEntity());
            DbContext.AddRange(DadosFixture.GerarLista_ProdutoReadEntity());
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
