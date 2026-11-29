
namespace papelaria_titan.Models
{
    public class ItemPedidoCompra
    {
        public int IdItemPedido { get; set; }
        public int IdPedidoCompra { get; set; }
        public int IdProduto { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
    }
}
