using System.ComponentModel.DataAnnotations; // Biblioteca para validações
using System.ComponentModel.DataAnnotations.Schema; // Biblioteca para mapeamento com banco

namespace SGDesafio.Models
{
    // Representa um usuário/colaborador vinculado a uma Empresa.
    public class Usuario
    {
        // Identificador único do usuário
        public int Id { get; set; }

        // Nome do colaborador - obrigatório
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome não pode ultrapassar 100 caracteres.")]
        public string Nome { get; set; }

        // CPF do colaborador - obrigatório e único por empresa , deve conter apenas numeros
        [Required(ErrorMessage = "O CPF é obrigatório.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "O CPF deve conter exatamente 11 números.")]
        public string CPF { get; set; }

        // Perfil (Ex: Colaborador, Gestor, etc.)
        [Required(ErrorMessage = "O perfil é obrigatório.")]
        [StringLength(50, ErrorMessage = "O perfil não pode ultrapassar 50 caracteres.")]
        public string Perfil { get; set; }

        // Situação do colaborador (true = ativo, false = desligado)
        public bool Ativo { get; set; } = true; // Por padrão todo novo usuário começa ativo

        // FK (chave estrangeira) para a empresa
        [Required(ErrorMessage = "O ID da empresa é obrigatório.")]
        public int EmpresaId { get; set; }

        // Relacionamento com a classe Empresa
        [ForeignKey("EmpresaId")]
        public Empresa Empresa { get; set; }
    }
}
