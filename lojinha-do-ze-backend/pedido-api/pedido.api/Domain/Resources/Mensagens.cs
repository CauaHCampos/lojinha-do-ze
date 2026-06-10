namespace pedido.api.Domain.Resources
{
    public static class Mensagens
    {
        public const string PedidoNaoEncontrado = "Pedido não encontrado.";
        
        // Mensagens de Validação de Input Genéricas
        public const string CampoObrigatorio = "O {0} é obrigatório.";
        public const string CampoObrigatorioFeminino = "A {0} é obrigatória.";
        public const string CampoExcedeLimite = "O {0} não pode exceder {1} caracteres.";
        public const string CampoInvalido = "O {0} informado é inválido.";
        public const string CampoValorMinimo = "O {0} deve ser maior que {1}.";
    }
}
