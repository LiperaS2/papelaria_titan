
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using papelaria_titan.Infra;
using papelaria_titan.Models;

namespace papelaria_titan.DAO
{
    public class MovimentacaoEstoqueDAO
    {
        private readonly ConexaoMySQL conexao = new ConexaoMySQL();

        public bool Registrar(MovimentacaoEstoque movimentacao)
        {
            if (movimentacao.Quantidade <= 0)
                throw new Exception("A quantidade deve ser maior que zero.");

            if (movimentacao.Tipo != "Entrada" &&
                movimentacao.Tipo != "Saida" &&
                movimentacao.Tipo != "Ajuste")
                throw new Exception("Tipo de movimentação inválido.");

            using (MySqlConnection banco = conexao.ObterConexao())
            {
                banco.Open();

                using (MySqlTransaction transacao = banco.BeginTransaction())
                {
                    try
                    {
                        string sqlConsulta = @"
                            SELECT quantidade_atual
                            FROM estoque
                            WHERE id_produto = @id_produto
                            FOR UPDATE";

                        int quantidadeAtual;

                        using (MySqlCommand comando = new MySqlCommand(
                            sqlConsulta, banco, transacao))
                        {
                            comando.Parameters.AddWithValue(
                                "@id_produto", movimentacao.IdProduto);

                            object resultado = comando.ExecuteScalar();

                            if (resultado == null)
                                throw new Exception(
                                    "Não existe registro de estoque para este produto.");

                            quantidadeAtual = Convert.ToInt32(resultado);
                        }

                        int novaQuantidade = quantidadeAtual;

                        if (movimentacao.Tipo == "Entrada")
                            novaQuantidade += movimentacao.Quantidade;
                        else if (movimentacao.Tipo == "Saida")
                            novaQuantidade -= movimentacao.Quantidade;
                        else if (movimentacao.Tipo == "Ajuste")
                            novaQuantidade = movimentacao.Quantidade;

                        if (novaQuantidade < 0)
                            throw new Exception(
                                "Estoque insuficiente para realizar esta saída.");

                        string sqlAtualizar = @"
                            UPDATE estoque
                            SET quantidade_atual = @quantidade
                            WHERE id_produto = @id_produto";

                        using (MySqlCommand comando = new MySqlCommand(
                            sqlAtualizar, banco, transacao))
                        {
                            comando.Parameters.AddWithValue(
                                "@quantidade", novaQuantidade);

                            comando.Parameters.AddWithValue(
                                "@id_produto", movimentacao.IdProduto);

                            comando.ExecuteNonQuery();
                        }

                        string sqlInserir = @"
                            INSERT INTO movimentacoes_estoque
                            (id_produto, id_usuario, tipo, quantidade, motivo)
                            VALUES
                            (@id_produto, @id_usuario, @tipo, @quantidade, @motivo)";

                        using (MySqlCommand comando = new MySqlCommand(
                            sqlInserir, banco, transacao))
                        {
                            comando.Parameters.AddWithValue(
                                "@id_produto", movimentacao.IdProduto);

                            comando.Parameters.AddWithValue(
                                "@id_usuario", movimentacao.IdUsuario);

                            comando.Parameters.AddWithValue(
                                "@tipo", movimentacao.Tipo);

                            comando.Parameters.AddWithValue(
                                "@quantidade", movimentacao.Quantidade);

                            comando.Parameters.AddWithValue(
                                "@motivo",
                                string.IsNullOrWhiteSpace(movimentacao.Motivo)
                                    ? (object)DBNull.Value
                                    : movimentacao.Motivo);

                            comando.ExecuteNonQuery();
                        }

                        transacao.Commit();
                        return true;
                    }
                    catch
                    {
                        transacao.Rollback();
                        throw;
                    }
                }
            }
        }

        // CONSULTAR HISTÓRICO
        public List<MovimentacaoEstoque> Listar()
        {
            List<MovimentacaoEstoque> movimentacoes =
                new List<MovimentacaoEstoque>();

            try
            {
                using (MySqlConnection banco = conexao.ObterConexao())
                {
                    string sql = @"
                        SELECT
                            m.id_movimentacao,
                            m.id_produto,
                            p.nome AS nome_produto,
                            m.id_usuario,
                            u.nome AS nome_usuario,
                            m.tipo,
                            m.quantidade,
                            m.motivo,
                            m.data_movimentacao
                        FROM movimentacoes_estoque m
                        INNER JOIN produtos p
                            ON m.id_produto = p.id_produto
                        INNER JOIN usuarios u
                            ON m.id_usuario = u.id_usuario
                        ORDER BY m.data_movimentacao DESC";

                    using (MySqlCommand comando =
                        new MySqlCommand(sql, banco))
                    {
                        banco.Open();

                        using (MySqlDataReader leitor =
                            comando.ExecuteReader())
                        {
                            while (leitor.Read())
                            {
                                MovimentacaoEstoque item =
                                    new MovimentacaoEstoque();

                                item.IdMovimentacao =
                                    Convert.ToInt32(leitor["id_movimentacao"]);

                                item.IdProduto =
                                    Convert.ToInt32(leitor["id_produto"]);

                                item.NomeProduto =
                                    leitor["nome_produto"].ToString();

                                item.IdUsuario =
                                    Convert.ToInt32(leitor["id_usuario"]);

                                item.NomeUsuario =
                                    leitor["nome_usuario"].ToString();

                                item.Tipo =
                                    leitor["tipo"].ToString();

                                item.Quantidade =
                                    Convert.ToInt32(leitor["quantidade"]);

                                item.Motivo =
                                    leitor["motivo"] == DBNull.Value
                                        ? ""
                                        : leitor["motivo"].ToString();

                                item.DataMovimentacao =
                                    Convert.ToDateTime(leitor["data_movimentacao"]);

                                movimentacoes.Add(item);
                            }
                        }
                    }
                }

                return movimentacoes;
            }
            catch (Exception erro)
            {
                throw new Exception(
                    "Erro ao consultar histórico de movimentações: "
                    + erro.Message);
            }
        }
    }
}
