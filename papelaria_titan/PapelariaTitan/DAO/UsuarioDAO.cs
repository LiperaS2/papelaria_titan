
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using papelaria_titan.Infra;
using papelaria_titan.Models;
using papelaria_titan.Seguranca;

namespace papelaria_titan.DAO
{
    public class UsuarioDAO
    {
        private readonly ConexaoMySQL conexao = new ConexaoMySQL();

        // CADASTRAR USUARIO
        public bool Cadastrar(Usuario usuario)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"INSERT INTO usuarios
                        (nome, email, senha_hash, nivel_acesso, status)
                        VALUES
                        (@nome, @email, @senha_hash, @nivel_acesso, @status)";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@nome", usuario.Nome);
                        comando.Parameters.AddWithValue("@email", usuario.Email);
                        comando.Parameters.AddWithValue("@senha_hash",
                            SegurancaSenha.GerarHash(usuario.SenhaHash));
                        comando.Parameters.AddWithValue("@nivel_acesso", usuario.NivelAcesso);
                        comando.Parameters.AddWithValue("@status", usuario.Status);

                        banco.Open();
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao cadastrar usuário: " + erro.Message);
            }
        }

        // BUSCAR USUARIO PELO EMAIL
        public Usuario BuscarPorEmail(string email)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"SELECT id_usuario, nome, email, senha_hash,
                                          nivel_acesso, status, data_cadastro
                                   FROM usuarios
                                   WHERE email = @email";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@email", email);
                        banco.Open();

                        using (MySqlDataReader leitor = comando.ExecuteReader())
                        {
                            if (leitor.Read())
                            {
                                return new Usuario
                                {
                                    IdUsuario = Convert.ToInt32(leitor["id_usuario"]),
                                    Nome = leitor["nome"].ToString(),
                                    Email = leitor["email"].ToString(),
                                    SenhaHash = leitor["senha_hash"].ToString(),
                                    NivelAcesso = leitor["nivel_acesso"].ToString(),
                                    Status = leitor["status"].ToString(),
                                    DataCadastro = Convert.ToDateTime(leitor["data_cadastro"])
                                };
                            }
                        }
                    }
                }

                return null;
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao consultar usuário: " + erro.Message);
            }
        }

        // VALIDAR LOGIN
        public bool ValidarLogin(string email, string senha)
        {
            Usuario usuario = BuscarPorEmail(email);

            if (usuario == null || usuario.Status != "Ativo")
                return false;

            string senhaHash = SegurancaSenha.GerarHash(senha);

            return usuario.SenhaHash == senhaHash;
        }

        // LISTAR TODOS OS USUARIOS
        public List<Usuario> Listar()
        {
            List<Usuario> usuarios = new List<Usuario>();

            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"SELECT id_usuario, nome, email,
                                          nivel_acesso, status, data_cadastro
                                   FROM usuarios
                                   ORDER BY nome";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        banco.Open();

                        using (MySqlDataReader leitor = comando.ExecuteReader())
                        {
                            while (leitor.Read())
                            {
                                usuarios.Add(new Usuario
                                {
                                    IdUsuario = Convert.ToInt32(leitor["id_usuario"]),
                                    Nome = leitor["nome"].ToString(),
                                    Email = leitor["email"].ToString(),
                                    NivelAcesso = leitor["nivel_acesso"].ToString(),
                                    Status = leitor["status"].ToString(),
                                    DataCadastro = Convert.ToDateTime(leitor["data_cadastro"])
                                });
                            }
                        }
                    }
                }

                return usuarios;
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao listar usuários: " + erro.Message);
            }
        }

        // LISTAR USUARIOS ATIVOS
        public List<Usuario> ListarAtivos()
        {
            List<Usuario> usuarios = new List<Usuario>();

            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"SELECT id_usuario, nome
                                   FROM usuarios
                                   WHERE status = 'Ativo'
                                   ORDER BY nome";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        banco.Open();

                        using (MySqlDataReader leitor = comando.ExecuteReader())
                        {
                            while (leitor.Read())
                            {
                                usuarios.Add(new Usuario
                                {
                                    IdUsuario = Convert.ToInt32(leitor["id_usuario"]),
                                    Nome = leitor["nome"].ToString()
                                });
                            }
                        }
                    }
                }

                return usuarios;
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao listar usuários ativos: " + erro.Message);
            }
        }

        // ATUALIZAR USUARIO
        public bool Atualizar(Usuario usuario)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql;

                    if (string.IsNullOrWhiteSpace(usuario.SenhaHash))
                    {
                        sql = @"UPDATE usuarios
                                SET nome = @nome,
                                    email = @email,
                                    nivel_acesso = @nivel,
                                    status = @status
                                WHERE id_usuario = @id";
                    }
                    else
                    {
                        sql = @"UPDATE usuarios
                                SET nome = @nome,
                                    email = @email,
                                    senha_hash = @senha,
                                    nivel_acesso = @nivel,
                                    status = @status
                                WHERE id_usuario = @id";
                    }

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@nome", usuario.Nome);
                        comando.Parameters.AddWithValue("@email", usuario.Email);
                        comando.Parameters.AddWithValue("@nivel", usuario.NivelAcesso);
                        comando.Parameters.AddWithValue("@status", usuario.Status);
                        comando.Parameters.AddWithValue("@id", usuario.IdUsuario);

                        if (!string.IsNullOrWhiteSpace(usuario.SenhaHash))
                        {
                            comando.Parameters.AddWithValue("@senha",
                                SegurancaSenha.GerarHash(usuario.SenhaHash));
                        }

                        banco.Open();
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao atualizar usuário: " + erro.Message);
            }
        }

        // DESATIVAR USUARIO
        public bool Excluir(int idUsuario)
        {
            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"UPDATE usuarios
                                   SET status = 'Inativo'
                                   WHERE id_usuario = @id";

                    using (MySqlCommand comando = new MySqlCommand(sql, banco))
                    {
                        comando.Parameters.AddWithValue("@id", idUsuario);

                        banco.Open();
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao desativar usuário: " + erro.Message);
            }
        }
    }
}
