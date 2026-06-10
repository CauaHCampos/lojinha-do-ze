using System;
using System.Collections.Generic;
using FluentValidation;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using produto.api.Application.UseCases.Produto;
using produto.api.Application.Validators;
using produto.api.Domain.Repositories;
using produto.api.Infra.Data;
using produto.api.Infra.Repositories;

namespace produto.api.tests.Configurations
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

            var configuration = new ConfigurationBuilder().Build();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddScoped<IProdutoRepository, ProdutoRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ICriarProdutoUseCase, CriarProdutoUseCase>();
            services.AddScoped<IBaixarEstoqueUseCase, BaixarEstoqueUseCase>();
            services.AddScoped<IObterProdutosHomeUseCase, ObterProdutosHomeUseCase>();
            services.AddValidatorsFromAssemblyContaining<CriarProdutoRequestValidator>();

            _serviceProvider = services.BuildServiceProvider();

            // Popular banco com dados padrão
            DbContext.AddRange(DadosFixture.GerarLista_ProdutoEntity());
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
