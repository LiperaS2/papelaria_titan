
using System;

namespace papelaria_titan.Models
{
    public class MovimentacaoEstoque
    {
        public int IdMovimentacao { get; set; }

        public int IdProduto { get; set; }

        public string NomeProduto { get; set; }

        public int IdUsuario { get; set; }

        public string NomeUsuario { get; set; }

        public string Tipo { get; set; }

        public int Quantidade { get; set; }

        public string Motivo { get; set; }

        public DateTime DataMovimentacao { get; set; }
    }
}
