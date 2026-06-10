using System.Collections.Generic;
using produto.api.Application.DTOs.Produto;
using produto.api.Domain.Entities;

namespace produto.api.tests.Configurations
{
    public static class DadosFixture
    {
        public static List<ProdutoEntity> GerarLista_ProdutoEntity()
        {
            var p1 = new ProdutoEntity("Teclado Mecânico", "Teclado mecânico RGB switch blue", 250.00m, 10, "http://exemplo.com/teclado.jpg");
            var p2 = new ProdutoEntity("Mouse Gamer", "Mouse gamer 16000 DPI", 150.00m, 5, "http://exemplo.com/mouse.jpg");
            var p3 = new ProdutoEntity("Fone de Ouvido", "Fone de ouvido Bluetooth", 100.00m, 0, "http://exemplo.com/fone.jpg");
            var p4 = new ProdutoEntity("Produto Inativo", "Produto desativado", 50.00m, 2, "http://exemplo.com/inativo.jpg");
            p4.Desativar();

            return new List<ProdutoEntity> { p1, p2, p3, p4 };
        }

        public static CriarProdutoRequest ObterCriarProdutoRequestValido()
        {
            return new CriarProdutoRequest
            {
                Nome = "Monitor UltraWide",
                Descricao = "Monitor 29 polegadas IPS",
                Preco = 1200.00m,
                QuantidadeEstoque = 15
            };
        }

        public static CriarProdutoRequest ObterCriarProdutoRequestPrecoInvalido()
        {
            return new CriarProdutoRequest
            {
                Nome = "Monitor UltraWide",
                Descricao = "Monitor 29 polegadas IPS",
                Preco = -10.00m,
                QuantidadeEstoque = 15
            };
        }
    }
}
