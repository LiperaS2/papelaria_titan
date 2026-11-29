
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using papelaria_titan.Infra;
using papelaria_titan.Models;

namespace papelaria_titan.DAO
{
    public class EstoqueDAO
    {
        private readonly ConexaoMySQL conexao = new ConexaoMySQL();

        public List<Estoque> Listar()
        {
            List<Estoque> estoques = new List<Estoque>();

            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"
                        SELECT
                            e.id_estoque,
                            e.id_produto,
                            p.nome AS nome_produto,
                            e.quantidade_atual,
                            e.quantidade_minima
                        FROM estoque e
                        INNER JOIN produtos p
                            ON e.id_produto = p.id_produto
                        ORDER BY p.nome";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        banco.Open();

                        using (MySqlDataReader leitor = comando.ExecuteReader())
                        {
                            while (leitor.Read())
                            {
                                estoques.Add(new Estoque
                                {
                                    IdEstoque = Convert.ToInt32(leitor["id_estoque"]),
                                    IdProduto = Convert.ToInt32(leitor["id_produto"]),
                                    NomeProduto = leitor["nome_produto"].ToString(),
                                    QuantidadeAtual = Convert.ToInt32(leitor["quantidade_atual"]),
                                    QuantidadeMinima = Convert.ToInt32(leitor["quantidade_minima"])
                                });
                            }
                        }
                    }
                }

                return estoques;
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao listar estoque: " + erro.Message);
            }
        }
    }
}
