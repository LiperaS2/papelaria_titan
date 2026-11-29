
using System;

namespace papelaria_titan.Models
{
    public class Produto
    {
        public int IdProduto { get; set; }
        public int IdCategoria { get; set; }
        public string Codigo { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal PrecoVenda { get; set; }
        public decimal PrecoCusto { get; set; }
        public string Status { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}
