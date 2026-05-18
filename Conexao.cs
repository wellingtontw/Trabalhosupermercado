using MySqlConnector;

namespace Sistema_Supermercado
{
    internal class Conexao
    {
        string conexao = "Server=127.0.0.1;Port=3307;Database=supermercado;Uid=supermercado;Pwd=123456;";

        public MySqlConnection ObterConexao()
        {
            return new MySqlConnection(conexao);
        }
    }
}