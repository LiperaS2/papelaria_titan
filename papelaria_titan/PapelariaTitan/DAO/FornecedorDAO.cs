
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using papelaria_titan.Infra;
using papelaria_titan.Models;

namespace papelaria_titan.DAO
{
    public class FornecedorDAO
    {
        private readonly ConexaoMySQL conexao = new ConexaoMySQL();

        public bool Cadastrar(Fornecedor fornecedor)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"INSERT INTO fornecedores
                        (nome, documento, email, telefone, endereco, status)
                        VALUES
                        (@nome, @documento, @email, @telefone, @endereco, @status)";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@nome", fornecedor.Nome);
                        comando.Parameters.AddWithValue("@documento", fornecedor.Documento);
                        comando.Parameters.AddWithValue("@email", fornecedor.Email);
                        comando.Parameters.AddWithValue("@telefone", fornecedor.Telefone);
                        comando.Parameters.AddWithValue("@endereco", fornecedor.Endereco);
                        comando.Parameters.AddWithValue("@status", fornecedor.Status);

                        banco.Open();
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao cadastrar fornecedor: " + erro.Message);
            }
        }

        public List<Fornecedor> Listar()
        {
            List<Fornecedor> fornecedores = new List<Fornecedor>();

            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"SELECT id_fornecedor, nome, documento,
                                          email, telefone, endereco, status
                                   FROM fornecedores
                                   ORDER BY nome";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        banco.Open();

                        using (MySqlDataReader leitor = comando.ExecuteReader())
                        {
                            while (leitor.Read())
                            {
                                fornecedores.Add(new Fornecedor
                                {
                                    IdFornecedor = Convert.ToInt32(leitor["id_fornecedor"]),
                                    Nome = leitor["nome"].ToString(),
                                    Documento = leitor["documento"].ToString(),
                                    Email = leitor["email"].ToString(),
                                    Telefone = leitor["telefone"].ToString(),
                                    Endereco = leitor["endereco"].ToString(),
                                    Status = leitor["status"].ToString()
                                });
                            }
                        }
                    }
                }

                return fornecedores;
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao listar fornecedores: " + erro.Message);
            }
        }

        public bool Atualizar(Fornecedor fornecedor)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"UPDATE fornecedores
                                   SET nome = @nome,
                                       documento = @documento,
                                       email = @email,
                                       telefone = @telefone,
                                       endereco = @endereco,
                                       status = @status
                                   WHERE id_fornecedor = @id";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@nome", fornecedor.Nome);
                        comando.Parameters.AddWithValue("@documento", fornecedor.Documento);
                        comando.Parameters.AddWithValue("@email", fornecedor.Email);
                        comando.Parameters.AddWithValue("@telefone", fornecedor.Telefone);
                        comando.Parameters.AddWithValue("@endereco", fornecedor.Endereco);
                        comando.Parameters.AddWithValue("@status", fornecedor.Status);
                        comando.Parameters.AddWithValue("@id", fornecedor.IdFornecedor);

                        banco.Open();
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao atualizar fornecedor: " + erro.Message);
            }
        }

        public bool Excluir(int idFornecedor)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"DELETE FROM fornecedores
                                   WHERE id_fornecedor = @id";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@id", idFornecedor);

                        banco.Open();
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao excluir fornecedor: " + erro.Message);
            }
        }
    }
}
