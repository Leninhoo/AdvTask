using DevExpress.Portable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvTask.Model
{
    public enum EstadoCivil
    {
        Solteiro,
        Casado,
        Divorciado,
        Viuvo,
        Separado
    }

    public class Endereco
    {
        public string Logradouro { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string? Complemento { get; set; }
        public string Bairro { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string CEP { get; set; } = string.Empty;
        public string UF { get; set; } = string.Empty;
    }

    public abstract class Cliente
    {
        public int Id { get; set; }
        public Endereco Endereco { get; set; } = new Endereco();
        public List<string> Telefones { get; set; } = new List<string>();
        public List<string> Emails { get; set; } = new List<string>();
        public DateTime DataCadastro { get; set; }
        public string? Observacao { get; set; }
    }

    public class PessoaJuridica : Cliente
    {
        public string? RazaoSocial { get; set; }
        public string? NomeFantasia { get; set; }
        public string? CNPJ { get; set; }
        public string? IE { get; set; }
    }

    public class PessoaFisica : Cliente
    {
        public string Nome { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public string? RG { get; set; }
        public DateTime DataNascimento { get; set; }
        public EstadoCivil EstadoCivil { get; set; }
        public string Ocupacao { get; set; } = string.Empty;
        public string Nacionalidade { get; set; } = string.Empty;
    }
}
