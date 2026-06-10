using System;
using System.Collections.Generic;

namespace pagamento.api.Domain.Entities
{
    public class PedidoReadEntity
    {
        public int Id { get; private set; }
        public decimal ValorTotal { get; private set; }
        
        private readonly List<PedidoItemReadEntity> _itens = new();
        public IReadOnlyCollection<PedidoItemReadEntity> Itens => _itens.AsReadOnly();

        public PedidoReadEntity(int id, decimal valorTotal, List<PedidoItemReadEntity> itens)
        {
            Id = id;
            ValorTotal = valorTotal;
            _itens = itens ?? new List<PedidoItemReadEntity>();
        }

        private PedidoReadEntity() { }
    }

    public class PedidoItemReadEntity
    {
        public int Id { get; private set; }
        public int PedidoId { get; private set; }
        public int ProdutoId { get; private set; }
        public int Quantidade { get; private set; }
        public decimal PrecoUnitario { get; private set; }

        public PedidoItemReadEntity(int id, int pedidoId, int produtoId, int quantidade, decimal precoUnitario)
        {
            Id = id;
            PedidoId = pedidoId;
            ProdutoId = produtoId;
            Quantidade = quantidade;
            PrecoUnitario = precoUnitario;
        }

        private PedidoItemReadEntity() { }
    }
}
