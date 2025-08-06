using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvTask.Model
{
    public enum Permissao
    {
        Administrador,
        Gerente,
        UsuarioComum
    }

    internal class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public DateTime DataCadastro { get; set; }
        public bool Ativo { get; set; } = true;
        public Permissao NivelPermissao { get; set; } = Permissao.UsuarioComum;
    }
}
