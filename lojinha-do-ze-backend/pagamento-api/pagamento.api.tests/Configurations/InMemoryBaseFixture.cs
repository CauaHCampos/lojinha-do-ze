using System;
using FluentValidation;
using MassTransit;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using pagamento.api.Application.UseCases.Pagamento;
using pagamento.api.Application.Validators;
using pagamento.api.Domain.Repositories;
using pagamento.api.Infra.Data;
using pagamento.api.Infra.Repositories;

namespace pagamento.api.tests.Configurations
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

            services.AddScoped<IPagamentoRepository, PagamentoRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IProcessarPagamentoUseCase, ProcessarPagamentoUseCase>();
            services.AddValidatorsFromAssemblyContaining<ProcessarPagamentoRequestValidator>();

            _serviceProvider = services.BuildServiceProvider();

            // Popular banco
            DbContext.AddRange(DadosFixture.GerarLista_PagamentoEntity());
            DbContext.AddRange(DadosFixture.GerarLista_PedidoReadEntity());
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
