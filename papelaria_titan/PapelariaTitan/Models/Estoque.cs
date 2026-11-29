
namespace papelaria_titan.Models
{
    public class Estoque
    {
        public int IdEstoque { get; set; }
        public int IdProduto { get; set; }
        public string NomeProduto { get; set; }
        public int QuantidadeAtual { get; set; }
        public int QuantidadeMinima { get; set; }

        public string Situacao
        {
            get
            {
                return QuantidadeAtual <= QuantidadeMinima
                    ? "ESTOQUE BAIXO"
                    : "NORMAL";
            }
        }
    }
}
