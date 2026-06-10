using System;

namespace produto.api.Domain.Entities
{
    public class ProdutoEntity
    {
        public int Id { get; private set; }
        public string Nome { get; private set; } = string.Empty;
        public string? Descricao { get; private set; }
        public decimal Preco { get; private set; }
        public int QuantidadeEstoque { get; private set; }
        public bool Ativo { get; private set; }
        public string? ImagemUrl { get; private set; }
        public DateTime CriadoEm { get; private set; }
        public DateTime? AtualizadoEm { get; private set; }

        public ProdutoEntity(string nome, string? descricao, decimal preco, int quantidadeEstoque, string? imagemUrl = null)
        {
            Nome = nome;
            Descricao = descricao;
            Preco = preco;
            QuantidadeEstoque = quantidadeEstoque;
            Ativo = true;
            ImagemUrl = imagemUrl;
            CriadoEm = DateTime.UtcNow;
            AtualizadoEm = DateTime.UtcNow;
        }

        public void DebitarEstoque(int quantidade)
        {
            if (quantidade <= 0)
                throw new ArgumentException("A quantidade a debitar deve ser maior que zero.");

            if (QuantidadeEstoque < quantidade)
                throw new InvalidOperationException("Estoque insuficiente.");

            QuantidadeEstoque -= quantidade;
            AtualizadoEm = DateTime.UtcNow;
        }

        public void Desativar()
        {
            Ativo = false;
            AtualizadoEm = DateTime.UtcNow;
        }

        private ProdutoEntity() { }
    }
}
