
using System;

namespace papelaria_titan.Models
{
    public class Promocao
    {
        public int IdPromocao { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public string TipoDesconto { get; set; }
        public decimal Desconto { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public string Status { get; set; }
    }
}
