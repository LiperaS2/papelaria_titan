
using MySql.Data.MySqlClient;

namespace papelaria_titan.Infra
{
    public class ConexaoMySQL
    {
        private readonly string conexao =
            "Server=localhost;Port=3308;Database=papelaria_titan;User ID=root;Password=SUASENHA;";

        public MySqlConnection ObterConexao()
        {
            return new MySqlConnection(conexao);
        }
    }
}
