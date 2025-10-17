using ApiDeTeste2.Domain;
using ApiDeTeste2.Domain.Enumerators;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiDeTeste2.Domain.Entities
{ 
    public class Pessoa: BaseModel
    {
        public int PessoaId { get; set; }

        public string Nome { get; set; }

        public string Cpf { get; set; }

        public DateTime DataDeNascimento { get; set; }

        public Sexo Sexo { get; set; }

        public string Naturalidade { get; set; }

        public string Nacionalidade { get; set; }
        public string Email { get; set; }

        public DateTime DataCadastro { get; set; }
        public DateTime DataAtualizacao { get; set; }

    }
}   