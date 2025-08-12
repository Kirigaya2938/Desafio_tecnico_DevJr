using System.Collections.Generic;

namespace SGDesafio.DTOs
{
    // DTO para retorno de dados da empresa
    public class EmpresaResponseDTO
    {
        public int Id { get; set; }
        public string NomeFantasia { get; set; }
        public string CNPJ { get; set; }
        public string Tipo { get; set; }

        // Apenas nomes dos colaboradores
        public List<string> Usuarios { get; set; }
    }
}
