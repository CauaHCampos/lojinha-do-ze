using System;
using System.Collections.Generic;

namespace pedido.api.Application.DTOs.Pedido
{
    public class PedidoResponse
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public decimal ValorTotal { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
        public List<PedidoItemResponse> Itens { get; set; } = new();

        public PedidoResponse(int id, int usuarioId, decimal valorTotal, string status, DateTime criadoEm, List<PedidoItemResponse> itens)
        {
            Id = id;
            UsuarioId = usuarioId;
            ValorTotal = valorTotal;
            Status = status;
            CriadoEm = criadoEm;
            Itens = itens;
        }

        public PedidoResponse() { }
    }

    public class PedidoItemResponse
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }

        public PedidoItemResponse(int id, int produtoId, int quantidade, decimal precoUnitario)
        {
            Id = id;
            ProdutoId = produtoId;
            Quantidade = quantidade;
            PrecoUnitario = precoUnitario;
        }

        public PedidoItemResponse() { }
    }
}
