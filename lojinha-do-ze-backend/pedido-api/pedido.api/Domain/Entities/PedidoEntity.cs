using System;
using System.Collections.Generic;

namespace pedido.api.Domain.Entities
{
    public enum PedidoStatus : short
    {
        Pendente = 0,
        Pago = 1,
        Enviado = 2,
        Cancelado = 3
    }

    public class PedidoEntity
    {
        public int Id { get; private set; }
        public int UsuarioId { get; private set; }
        public decimal ValorTotal { get; private set; }
        public PedidoStatus Status { get; private set; } = PedidoStatus.Pendente;
        public DateTime CriadoEm { get; private set; }
        public DateTime? AtualizadoEm { get; private set; }

        private readonly List<PedidoItemEntity> _itens = new();
        public IReadOnlyCollection<PedidoItemEntity> Itens => _itens.AsReadOnly();

        public PedidoEntity(int usuarioId, decimal valorTotal, List<PedidoItemEntity> itens)
        {
            UsuarioId = usuarioId;
            ValorTotal = valorTotal;
            _itens = itens ?? new List<PedidoItemEntity>();
            Status = PedidoStatus.Pendente;
            CriadoEm = DateTime.UtcNow;
        }

        private PedidoEntity() { }

        public void AtualizarStatus(PedidoStatus status)
        {
            Status = status;
            AtualizadoEm = DateTime.UtcNow;
        }

        public void AtualizarStatus(string status)
        {
            if (Enum.TryParse<PedidoStatus>(status, true, out var parsedStatus))
            {
                Status = parsedStatus;
            }
            else
            {
                throw new ArgumentException($"Status inválido: {status}");
            }
            AtualizadoEm = DateTime.UtcNow;
        }
    }

    public class PedidoItemEntity
    {
        public int Id { get; private set; }
        public int PedidoId { get; private set; }
        public int ProdutoId { get; private set; }
        public int Quantidade { get; private set; }
        public decimal PrecoUnitario { get; private set; }

        public PedidoItemEntity(int produtoId, int quantidade, decimal precoUnitario)
        {
            ProdutoId = produtoId;
            Quantidade = quantidade;
            PrecoUnitario = precoUnitario;
        }

        private PedidoItemEntity() { }
    }
}
