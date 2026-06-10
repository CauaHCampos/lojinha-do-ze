using System.Collections.Generic;

namespace produto.api.Application.DTOs.Produto
{
    public class PagedProdutosResponse
    {
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public IEnumerable<ProdutoResponse> Itens { get; set; } = [];
    }
}
