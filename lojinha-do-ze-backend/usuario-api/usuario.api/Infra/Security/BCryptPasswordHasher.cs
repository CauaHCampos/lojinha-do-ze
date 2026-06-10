using usuario.api.Domain.Interfaces;
using BCryptNet = BCrypt.Net.BCrypt;

namespace usuario.api.Infra.Security
{
    public class BCryptPasswordHasher : IPasswordHasher
    {
        public string Hash(string password)
        {
            return BCryptNet.HashPassword(password);
        }

        public bool Verify(string password, string hashedPassword)
        {
            return BCryptNet.Verify(password, hashedPassword);
        }
    }
}
