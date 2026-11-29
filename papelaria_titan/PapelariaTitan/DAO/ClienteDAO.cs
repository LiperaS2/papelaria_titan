
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using papelaria_titan.Infra;
using papelaria_titan.Models;

namespace papelaria_titan.DAO
{
    public class ClienteDAO
    {
        private readonly ConexaoMySQL conexao = new ConexaoMySQL();

        public bool Cadastrar(Cliente cliente)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"INSERT INTO clientes
                        (nome, cpf, telefone, email, endereco)
                        VALUES
                        (@nome, @cpf, @telefone, @email, @endereco)";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@nome", cliente.Nome);
                        comando.Parameters.AddWithValue("@cpf", cliente.CPF);
                        comando.Parameters.AddWithValue("@telefone", cliente.Telefone);
                        comando.Parameters.AddWithValue("@email", cliente.Email);
                        comando.Parameters.AddWithValue("@endereco", cliente.Endereco);

                        banco.Open();
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao cadastrar cliente: " + erro.Message);
            }
        }

        public List<Cliente> Listar()
        {
            List<Cliente> clientes = new List<Cliente>();

            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"SELECT id_cliente, nome, cpf,
                                          telefone, email, endereco
                                   FROM clientes
                                   ORDER BY nome";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        banco.Open();

                        using (MySqlDataReader leitor = comando.ExecuteReader())
                        {
                            while (leitor.Read())
                            {
                                clientes.Add(new Cliente
                                {
                                    IdCliente = Convert.ToInt32(leitor["id_cliente"]),
                                    Nome = leitor["nome"].ToString(),
                                    CPF = leitor["cpf"].ToString(),
                                    Telefone = leitor["telefone"].ToString(),
                                    Email = leitor["email"].ToString(),
                                    Endereco = leitor["endereco"].ToString()
                                });
                            }
                        }
                    }
                }

                return clientes;
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao listar clientes: " + erro.Message);
            }
        }

        public bool Atualizar(Cliente cliente)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"UPDATE clientes
                                   SET nome = @nome,
                                       cpf = @cpf,
                                       telefone = @telefone,
                                       email = @email,
                                       endereco = @endereco
                                   WHERE id_cliente = @id";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@nome", cliente.Nome);
                        comando.Parameters.AddWithValue("@cpf", cliente.CPF);
                        comando.Parameters.AddWithValue("@telefone", cliente.Telefone);
                        comando.Parameters.AddWithValue("@email", cliente.Email);
                        comando.Parameters.AddWithValue("@endereco", cliente.Endereco);
                        comando.Parameters.AddWithValue("@id", cliente.IdCliente);

                        banco.Open();
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao atualizar cliente: " + erro.Message);
            }
        }

        public bool Excluir(int idCliente)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"DELETE FROM clientes
                                   WHERE id_cliente = @id";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@id", idCliente);

                        banco.Open();
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao excluir cliente: " + erro.Message);
            }
        }
    }
}
