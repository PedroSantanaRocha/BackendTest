using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackendTest.Model
{
    [Index(nameof(Cnpj), IsUnique = true)]
    [Index(nameof(NumeroCnh), IsUnique = true)]
    [Table("entregador")]
    public class Entregador
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("nome")]
        [Required]
        public string Nome { get; set; } = string.Empty;

        [Column("cnpj")]
        [Required]
        public string Cnpj { get; set; } = string.Empty;

        [Column("data_nascimento")]
        [Required]
        public DateTime DataNascimento { get; set; }

        [Column("numero_cnh")]
        [Required]
        public string NumeroCnh { get; set; } = string.Empty;

        [Column("tipo_cnh")]
        [Required]
        public string TipoCnh { get; set; } = string.Empty;

        [Column("imagem_cnh")]
        public string? ImagemCnh { get; set; } 

        public Entregador() { }

        public Entregador(int id, string nome, string cnpj, DateTime dataNascimento, string numeroCnh, string tipoCnh, string? imagemCnh = null)
        {
            Id = id;
            Nome = nome;
            Cnpj = cnpj;
            DataNascimento = dataNascimento;
            NumeroCnh = numeroCnh;
            TipoCnh = tipoCnh;
            ImagemCnh = imagemCnh;
        }
    }
}
