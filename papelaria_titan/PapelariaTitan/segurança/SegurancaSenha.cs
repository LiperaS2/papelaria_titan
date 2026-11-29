
using System.Security.Cryptography;
using System.Text;

namespace papelaria_titan.Seguranca
{
    public class SegurancaSenha
    {
        public static string GerarHash(string senha)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(senha);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder resultado = new StringBuilder();

                foreach (byte item in hash)
                {
                    resultado.Append(item.ToString("x2"));
                }

                return resultado.ToString();
            }
        }
    }
}
