using System.ComponentModel.DataAnnotations; // Biblioteca para usar [Required], [StringLength] etc.
namespace SGDesafio.Models
{
    // Representa uma Pessoa Jurídica (Empresa) no sistema.
    public class Empresa
    {
        // Identificador único da empresa (gerado automaticamente pelo banco)
        public int Id { get; set; }

        // Nome fantasia da empresa - obrigatório
        [Required(ErrorMessage = "O nome fantasia é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome fantasia não pode ultrapassar 100 caracteres.")]
        public string NomeFantasia { get; set; }

        // CNPJ da empresa - obrigatório e único contendo somente numeros
        [Required(ErrorMessage = "O CNPJ é obrigatório.")]
        [StringLength(14, MinimumLength = 14, ErrorMessage = "O CNPJ deve conter exatamente 14 números.")]
        public string CNPJ { get; set; }

        // Tipo da empresa (ex: Matriz, Filial, etc.) - opcional
        public string? Tipo { get; set; }


        // Relacionamento com usuários (1:N)
        public List<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}
