namespace pagamento.api.Domain.Resources
{
    public static class Mensagens
    {
        public const string PagamentoRecusadoValorInvalido = "Pagamento recusado: valor deve ser maior que zero.";
        public const string PedidoNaoEncontrado = "Pedido não encontrado.";
        
        // Mensagens de Validação Genéricas
        public const string CampoObrigatorio = "O {0} é obrigatório.";
        public const string CampoValorMinimo = "O {0} deve ser maior que {1}.";
    }
}
