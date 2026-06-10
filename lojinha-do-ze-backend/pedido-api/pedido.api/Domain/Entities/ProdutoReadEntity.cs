namespace pedido.api.Domain.Entities
{
    public class ProdutoReadEntity
    {
        public int Id { get; private set; }
        public string Nome { get; private set; } = string.Empty;
        public decimal Preco { get; private set; }
        public bool Ativo { get; private set; }

        public ProdutoReadEntity(int id, string nome, decimal preco, bool ativo)
        {
            Id = id;
            Nome = nome;
            Preco = preco;
            Ativo = ativo;
        }

        private ProdutoReadEntity() { }
    }
}
