using System;

namespace BackendTest.ViewModel
{
    public class EntregadorViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Cnpj { get; set; } = string.Empty;
        public DateTime DataNascimento { get; set; }
        public string NumeroCnh { get; set; } = string.Empty;
        public string TipoCnh { get; set; } = string.Empty;
        public IFormFile? ImagemCnh { get; set; }
    }
}

