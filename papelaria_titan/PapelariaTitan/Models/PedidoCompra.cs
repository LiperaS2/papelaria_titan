
using System;

namespace papelaria_titan.Models
{
    public class PedidoCompra
    {
        public int IdPedidoCompra { get; set; }
        public int IdFornecedor { get; set; }
        public int IdUsuario { get; set; }
        public DateTime DataPedido { get; set; }
        public decimal ValorTotal { get; set; }
        public string Status { get; set; }
    }
}
