
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using papelaria_titan.Infra;
using papelaria_titan.Models;

namespace papelaria_titan.DAO
{
    public class PedidoCompraDAO
    {
        private readonly ConexaoMySQL conexao = new ConexaoMySQL();

        // REGISTRAR PEDIDO DE COMPRA
        public bool Registrar(PedidoCompra pedido, List<ItemPedidoCompra> itens)
        {
            using (MySqlConnection banco = conexao.ObterConexao())
            {
                banco.Open();

                using (MySqlTransaction transacao = banco.BeginTransaction())
                {
                    try
                    {
                        string sqlPedido = @"
                            INSERT INTO pedidos_compra
                            (id_fornecedor, id_usuario, data_pedido,
                             valor_total, status)
                            VALUES
                            (@fornecedor, @usuario, NOW(),
                             @total, @status)";

                        using (MySqlCommand comando = new MySqlCommand(
                            sqlPedido, banco, transacao))
                        {
                            comando.Parameters.AddWithValue("@fornecedor", pedido.IdFornecedor);
                            comando.Parameters.AddWithValue("@usuario", pedido.IdUsuario);
                            comando.Parameters.AddWithValue("@total", pedido.ValorTotal);
                            comando.Parameters.AddWithValue("@status", pedido.Status);

                            comando.ExecuteNonQuery();
                        }

                        int idPedido = Convert.ToInt32(
                            new MySqlCommand(
                                "SELECT LAST_INSERT_ID()", banco, transacao
                            ).ExecuteScalar()
                        );

                        foreach (ItemPedidoCompra item in itens)
                        {
                            string sqlItem = @"
                                INSERT INTO itens_pedido_compra
                                (id_pedido_compra, id_produto,
                                 quantidade, preco_unitario)
                                VALUES
                                (@pedido, @produto, @quantidade, @preco)";

                            using (MySqlCommand comando = new MySqlCommand(
                                sqlItem, banco, transacao))
                            {
                                comando.Parameters.AddWithValue("@pedido", idPedido);
                                comando.Parameters.AddWithValue("@produto", item.IdProduto);
                                comando.Parameters.AddWithValue("@quantidade", item.Quantidade);
                                comando.Parameters.AddWithValue("@preco", item.PrecoUnitario);

                                comando.ExecuteNonQuery();
                            }

                            string sqlEstoque = @"
                                UPDATE estoque
                                SET quantidade_atual = quantidade_atual + @quantidade
                                WHERE id_produto = @produto";

                            using (MySqlCommand comando = new MySqlCommand(
                                sqlEstoque, banco, transacao))
                            {
                                comando.Parameters.AddWithValue("@quantidade", item.Quantidade);
                                comando.Parameters.AddWithValue("@produto", item.IdProduto);

                                int linhas = comando.ExecuteNonQuery();

                                if (linhas == 0)
                                {
                                    throw new Exception(
                                        "Não foi encontrado estoque para o produto ID "
                                        + item.IdProduto);
                                }
                            }
                        }

                        transacao.Commit();
                        return true;
                    }
                    catch (Exception erro)
                    {
                        transacao.Rollback();
                        throw new Exception(
                            "Erro ao registrar pedido de compra: " + erro.Message);
                    }
                }
            }
        }

        // LISTAR PEDIDOS DE COMPRA
        public List<PedidoCompra> Listar()
        {
            List<PedidoCompra> pedidos = new List<PedidoCompra>();

            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"
                        SELECT id_pedido_compra, id_fornecedor,
                               id_usuario, data_pedido,
                               valor_total, status
                        FROM pedidos_compra
                        ORDER BY id_pedido_compra DESC";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        banco.Open();

                        using (MySqlDataReader leitor = comando.ExecuteReader())
                        {
                            while (leitor.Read())
                            {
                                pedidos.Add(new PedidoCompra
                                {
                                    IdPedidoCompra = Convert.ToInt32(leitor["id_pedido_compra"]),
                                    IdFornecedor = Convert.ToInt32(leitor["id_fornecedor"]),
                                    IdUsuario = Convert.ToInt32(leitor["id_usuario"]),
                                    DataPedido = Convert.ToDateTime(leitor["data_pedido"]),
                                    ValorTotal = Convert.ToDecimal(leitor["valor_total"]),
                                    Status = leitor["status"].ToString()
                                });
                            }
                        }
                    }
                }

                return pedidos;
            }
            catch (Exception erro)
            {
                throw new Exception(
                    "Erro ao listar pedidos de compra: " + erro.Message);
            }
        }
    }
}
