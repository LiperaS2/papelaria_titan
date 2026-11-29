
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using papelaria_titan.Infra;
using papelaria_titan.Models;

namespace papelaria_titan.DAO
{
    public class ProdutoDAO
    {
        private readonly ConexaoMySQL conexao = new ConexaoMySQL();

        // CADASTRAR PRODUTO
        public bool Cadastrar(Produto produto)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"INSERT INTO produtos
                        (id_categoria, codigo, nome, descricao,
                         preco_venda, preco_custo, status)
                        VALUES
                        (@id_categoria, @codigo, @nome, @descricao,
                         @preco_venda, @preco_custo, @status)";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@id_categoria", produto.IdCategoria);
                        comando.Parameters.AddWithValue("@codigo", produto.Codigo);
                        comando.Parameters.AddWithValue("@nome", produto.Nome);
                        comando.Parameters.AddWithValue("@descricao", produto.Descricao);
                        comando.Parameters.AddWithValue("@preco_venda", produto.PrecoVenda);
                        comando.Parameters.AddWithValue("@preco_custo", produto.PrecoCusto);
                        comando.Parameters.AddWithValue("@status", produto.Status);

                        banco.Open();
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao cadastrar produto: " + erro.Message);
            }
        }

        // LISTAR TODOS OS PRODUTOS
        public List<Produto> Listar()
        {
            List<Produto> produtos = new List<Produto>();

            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"SELECT id_produto, id_categoria, codigo,
                                          nome, descricao, preco_venda,
                                          preco_custo, status, data_cadastro
                                   FROM produtos
                                   ORDER BY nome";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        banco.Open();

                        using (MySqlDataReader leitor = comando.ExecuteReader())
                        {
                            while (leitor.Read())
                            {
                                produtos.Add(new Produto
                                {
                                    IdProduto = Convert.ToInt32(leitor["id_produto"]),
                                    IdCategoria = Convert.ToInt32(leitor["id_categoria"]),
                                    Codigo = leitor["codigo"].ToString(),
                                    Nome = leitor["nome"].ToString(),
                                    Descricao = leitor["descricao"] == DBNull.Value
                                        ? ""
                                        : leitor["descricao"].ToString(),
                                    PrecoVenda = Convert.ToDecimal(leitor["preco_venda"]),
                                    PrecoCusto = Convert.ToDecimal(leitor["preco_custo"]),
                                    Status = leitor["status"].ToString(),
                                    DataCadastro = Convert.ToDateTime(leitor["data_cadastro"])
                                });
                            }
                        }
                    }
                }

                return produtos;
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao listar produtos: " + erro.Message);
            }
        }

        // LISTAR PRODUTOS ATIVOS
        public List<Produto> ListarAtivos()
        {
            List<Produto> produtos = new List<Produto>();

            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"
                        SELECT
                            id_produto,
                            nome,
                            preco_venda,
                            preco_custo
                        FROM produtos
                        WHERE status = 'Ativo'
                        ORDER BY nome";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        banco.Open();

                        using (MySqlDataReader leitor = comando.ExecuteReader())
                        {
                            while (leitor.Read())
                            {
                                produtos.Add(new Produto
                                {
                                    IdProduto = Convert.ToInt32(leitor["id_produto"]),
                                    Nome = leitor["nome"].ToString(),
                                    PrecoVenda = Convert.ToDecimal(leitor["preco_venda"]),
                                    PrecoCusto = Convert.ToDecimal(leitor["preco_custo"])
                                });
                            }
                        }
                    }
                }

                return produtos;
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao listar produtos ativos: " + erro.Message);
            }
        }

        // ATUALIZAR PRODUTO
        public bool Atualizar(Produto produto)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"UPDATE produtos
                                   SET id_categoria = @id_categoria,
                                       codigo = @codigo,
                                       nome = @nome,
                                       descricao = @descricao,
                                       preco_venda = @preco_venda,
                                       preco_custo = @preco_custo,
                                       status = @status
                                   WHERE id_produto = @id";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@id_categoria", produto.IdCategoria);
                        comando.Parameters.AddWithValue("@codigo", produto.Codigo);
                        comando.Parameters.AddWithValue("@nome", produto.Nome);
                        comando.Parameters.AddWithValue("@descricao", produto.Descricao);
                        comando.Parameters.AddWithValue("@preco_venda", produto.PrecoVenda);
                        comando.Parameters.AddWithValue("@preco_custo", produto.PrecoCusto);
                        comando.Parameters.AddWithValue("@status", produto.Status);
                        comando.Parameters.AddWithValue("@id", produto.IdProduto);

                        banco.Open();
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao atualizar produto: " + erro.Message);
            }
        }

        // EXCLUIR PRODUTO
        public bool Excluir(int idProduto)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"DELETE FROM produtos
                                   WHERE id_produto = @id";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@id", idProduto);

                        banco.Open();
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao excluir produto: " + erro.Message);
            }
        }
    }
}
