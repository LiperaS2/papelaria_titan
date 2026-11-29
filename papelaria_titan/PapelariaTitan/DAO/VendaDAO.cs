
using MySql.Data.MySqlClient;
using papelaria_titan.Infra;
using papelaria_titan.Models;
using System;
using System.Collections.Generic;

namespace papelaria_titan.DAO
{
    public class VendaDAO
    {
        // REGISTRAR VENDA
        public int Registrar(Venda venda, List<ItemVenda> itens)
        {
            using (MySqlConnection conexao =
                new ConexaoMySQL().ObterConexao())
            {
                conexao.Open();

                using (MySqlTransaction transacao =
                    conexao.BeginTransaction())
                {
                    try
                    {
                        string sqlVenda = @"
                            INSERT INTO vendas
                            (id_cliente, id_usuario, data_venda, valor_total, status)
                            VALUES
                            (@cliente, @usuario, NOW(), @total, @status);

                            SELECT LAST_INSERT_ID();";

                        int idVenda;

                        using (MySqlCommand comando =
                            new MySqlCommand(sqlVenda, conexao, transacao))
                        {
                            comando.Parameters.AddWithValue(
                                "@cliente",
                                venda.IdCliente.HasValue
                                    ? (object)venda.IdCliente.Value
                                    : DBNull.Value);

                            comando.Parameters.AddWithValue(
                                "@usuario", venda.IdUsuario);

                            comando.Parameters.AddWithValue(
                                "@total", venda.ValorTotal);

                            comando.Parameters.AddWithValue(
                                "@status", venda.Status);

                            idVenda = Convert.ToInt32(
                                comando.ExecuteScalar());
                        }

                        foreach (ItemVenda item in itens)
                        {
                            string sqlItem = @"
                                INSERT INTO itens_venda
                                (id_venda, id_produto, quantidade, preco_unitario, subtotal)
                                VALUES
                                (@venda, @produto, @quantidade, @preco, @subtotal)";

                            using (MySqlCommand comando =
                                new MySqlCommand(sqlItem, conexao, transacao))
                            {
                                comando.Parameters.AddWithValue(
                                    "@venda", idVenda);

                                comando.Parameters.AddWithValue(
                                    "@produto", item.IdProduto);

                                comando.Parameters.AddWithValue(
                                    "@quantidade", item.Quantidade);

                                comando.Parameters.AddWithValue(
                                    "@preco", item.PrecoUnitario);

                                comando.Parameters.AddWithValue(
                                    "@subtotal", item.Subtotal);

                                comando.ExecuteNonQuery();
                            }

                            string sqlEstoque = @"
                                UPDATE estoque
                                SET quantidade_atual = quantidade_atual - @quantidade
                                WHERE id_produto = @produto
                                AND quantidade_atual >= @quantidade";

                            using (MySqlCommand comando =
                                new MySqlCommand(sqlEstoque, conexao, transacao))
                            {
                                comando.Parameters.AddWithValue(
                                    "@quantidade", item.Quantidade);

                                comando.Parameters.AddWithValue(
                                    "@produto", item.IdProduto);

                                int linhas = comando.ExecuteNonQuery();

                                if (linhas == 0)
                                {
                                    throw new Exception(
                                        "Estoque insuficiente para o produto ID "
                                        + item.IdProduto);
                                }
                            }
                        }

                        transacao.Commit();

                        return idVenda;
                    }
                    catch
                    {
                        transacao.Rollback();
                        throw;
                    }
                }
            }
        }

        // LISTAR HISTORICO DE VENDAS
        public List<Venda> Listar()
        {
            List<Venda> vendas = new List<Venda>();

            using (MySqlConnection conexao =
                new ConexaoMySQL().ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    SELECT
                        v.id_venda,
                        v.id_cliente,
                        v.id_usuario,
                        COALESCE(c.nome, 'Cliente não informado') AS nome_cliente,
                        u.nome AS nome_usuario,
                        v.data_venda,
                        v.valor_total,
                        v.status
                    FROM vendas v
                    LEFT JOIN clientes c
                        ON v.id_cliente = c.id_cliente
                    INNER JOIN usuarios u
                        ON v.id_usuario = u.id_usuario
                    ORDER BY v.id_venda DESC";

                using (MySqlCommand comando =
                    new MySqlCommand(sql, conexao))
                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    while (leitor.Read())
                    {
                        Venda venda = new Venda();

                        venda.IdVenda =
                            Convert.ToInt32(leitor["id_venda"]);

                        venda.IdCliente =
                            leitor["id_cliente"] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(leitor["id_cliente"]);

                        venda.IdUsuario =
                            Convert.ToInt32(leitor["id_usuario"]);

                        venda.NomeCliente =
                            leitor["nome_cliente"].ToString();

                        venda.NomeUsuario =
                            leitor["nome_usuario"].ToString();

                        venda.DataVenda =
                            Convert.ToDateTime(leitor["data_venda"]);

                        venda.ValorTotal =
                            Convert.ToDecimal(leitor["valor_total"]);

                        venda.Status =
                            leitor["status"].ToString();

                        vendas.Add(venda);
                    }
                }
            }

            return vendas;
        }
    }
}
