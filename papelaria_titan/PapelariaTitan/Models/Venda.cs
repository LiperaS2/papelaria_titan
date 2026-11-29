
using System;

namespace papelaria_titan.Models
{
    public class Venda
    {
        public int IdVenda { get; set; }
        public int? IdCliente { get; set; }
        public int IdUsuario { get; set; }

        public string NomeCliente { get; set; }
        public string NomeUsuario { get; set; }

        public DateTime DataVenda { get; set; }
        public decimal ValorTotal { get; set; }
        public string Status { get; set; }
    }
}
