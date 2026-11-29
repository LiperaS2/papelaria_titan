
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using papelaria_titan.Infra;
using papelaria_titan.Models;

namespace papelaria_titan.DAO
{
    public class CategoriaDAO
    {
        private readonly ConexaoMySQL conexao = new ConexaoMySQL();

        // CADASTRAR CATEGORIA
        public bool Cadastrar(Categoria categoria)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"INSERT INTO categorias (nome, descricao)
                                   VALUES (@nome, @descricao)";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@nome", categoria.Nome);
                        comando.Parameters.AddWithValue("@descricao", categoria.Descricao);

                        banco.Open();

                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao cadastrar categoria: " + erro.Message);
            }
        }

        // LISTAR CATEGORIAS
        public List<Categoria> Listar()
        {
            List<Categoria> categorias = new List<Categoria>();

            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"SELECT id_categoria, nome, descricao
                                   FROM categorias
                                   ORDER BY nome";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        banco.Open();

                        using (MySqlDataReader leitor = comando.ExecuteReader())
                        {
                            while (leitor.Read())
                            {
                                categorias.Add(new Categoria
                                {
                                    IdCategoria = Convert.ToInt32(leitor["id_categoria"]),
                                    Nome = leitor["nome"].ToString(),
                                    Descricao = leitor["descricao"] == DBNull.Value
                                        ? ""
                                        : leitor["descricao"].ToString()
                                });
                            }
                        }
                    }
                }

                return categorias;
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao listar categorias: " + erro.Message);
            }
        }

        // ATUALIZAR CATEGORIA
        public bool Atualizar(Categoria categoria)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"UPDATE categorias
                                   SET nome = @nome,
                                       descricao = @descricao
                                   WHERE id_categoria = @id";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@nome", categoria.Nome);
                        comando.Parameters.AddWithValue("@descricao", categoria.Descricao);
                        comando.Parameters.AddWithValue("@id", categoria.IdCategoria);

                        banco.Open();

                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao atualizar categoria: " + erro.Message);
            }
        }

        // EXCLUIR CATEGORIA
        public bool Excluir(int idCategoria)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"DELETE FROM categorias
                                   WHERE id_categoria = @id";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@id", idCategoria);

                        banco.Open();

                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao excluir categoria: " + erro.Message);
            }
        }
    }
}
