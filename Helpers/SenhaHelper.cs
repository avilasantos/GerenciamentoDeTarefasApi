using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;
using System.Text;

namespace GerenciamentoDeTarefasApi.Helpers
{
  public static class SenhaHelper
  {
    public static string GerarHash(string senha, out byte[] salt)
    {
      salt = RandomNumberGenerator.GetBytes(16);

      var hash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
      password: senha,
      salt: salt,
      prf: KeyDerivationPrf.HMACSHA256,
      iterationCount: 10000,
      numBytesRequested: 32 
      ));

      return hash;
    }

    public static bool Verificar(string senha, string hash, byte[] salt)
    {
      var verificarHash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
          password: senha,
          salt: salt,
          prf: KeyDerivationPrf.HMACSHA256,
          iterationCount: 10000,
          numBytesRequested: 32
      ));

      return verificarHash == hash;
    }
  }
}