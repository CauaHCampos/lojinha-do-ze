using System.Collections.Generic;
using usuario.api.Application.DTOs.Auth;
using usuario.api.Domain.Entities;
using usuario.api.Domain.Interfaces;

namespace usuario.api.tests.Configurations
{
    public static class DadosFixture
    {
        public static List<UsuarioEntity> GerarLista_UsuarioEntity(IPasswordHasher passwordHasher)
        {
            return new List<UsuarioEntity>
            {
                new UsuarioEntity("Maria Souza", "maria.souza@email.com", passwordHasher.Hash("SenhaCorreta123!")),
                new UsuarioEntity("Usuario Existente", "duplicado@email.com", passwordHasher.Hash("SenhaAntiga123"))
            };
        }

        public static RegistrarUsuarioRequest ObterRegistrarUsuarioRequestValido()
        {
            return new RegistrarUsuarioRequest
            {
                Nome = "José da Silva",
                Email = "jose.silva@email.com",
                Senha = "SenhaForte123!"
            };
        }

        public static RegistrarUsuarioRequest ObterRegistrarUsuarioRequestDuplicado()
        {
            return new RegistrarUsuarioRequest
            {
                Nome = "Outro Usuario",
                Email = "duplicado@email.com",
                Senha = "SenhaNova123!"
            };
        }

        public static LoginRequest ObterLoginRequestValido()
        {
            return new LoginRequest
            {
                Email = "maria.souza@email.com",
                Senha = "SenhaCorreta123!"
            };
        }

        public static LoginRequest ObterLoginRequestSenhaIncorreta()
        {
            return new LoginRequest
            {
                Email = "maria.souza@email.com",
                Senha = "SenhaIncorreta_errada"
            };
        }

        public static LoginRequest ObterLoginRequestEmailInexistente()
        {
            return new LoginRequest
            {
                Email = "naoexiste@email.com",
                Senha = "QualquerSenha123!"
            };
        }
    }
}
