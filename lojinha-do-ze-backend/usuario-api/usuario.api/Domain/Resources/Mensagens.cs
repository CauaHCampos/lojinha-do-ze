namespace usuario.api.Domain.Resources
{
    public static class Mensagens
    {
        public const string EmailJaEmUso = "E-mail já está em uso.";
        public const string CredenciaisInvalidas = "Credenciais inválidas.";

        // Mensagens de Validação
        public const string CampoObrigatorio = "O {0} é obrigatório.";
        public const string CampoObrigatorioFeminino = "A {0} é obrigatória.";
        public const string CampoExcedeLimite = "O {0} não pode exceder {1} caracteres.";
        public const string CampoInvalido = "O {0} informado é inválido.";
        public const string CampoMinimoCaracteres = "A {0} deve ter no mínimo {1} caracteres.";
    }
}
