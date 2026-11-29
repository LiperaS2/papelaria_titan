
using System;

namespace papelaria_titan.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string SenhaHash { get; set; }
        public string NivelAcesso { get; set; }
        public string Status { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}
