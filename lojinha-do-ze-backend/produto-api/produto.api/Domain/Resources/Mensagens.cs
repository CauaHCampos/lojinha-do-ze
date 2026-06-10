namespace produto.api.Domain.Resources
{
    public static class Mensagens
    {
        public const string ProdutoNaoEncontrado = "Produto não encontrado.";
        public const string EstoqueInsuficiente = "Estoque insuficiente para o produto {0}.";
        
        // Mensagens de Validação Genéricas
        public const string CampoObrigatorio = "O {0} é obrigatório.";
        public const string CampoExcedeLimite = "O {0} não pode exceder {1} caracteres.";
        public const string CampoValorMinimo = "O {0} deve ser maior que {1}.";
    }
}
