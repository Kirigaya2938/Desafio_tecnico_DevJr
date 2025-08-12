namespace SGDesafio.DTOs
{
    // DTO para criar uma nova empresa
    public class EmpresaCreateDTO
    {
        public string NomeFantasia { get; set; }
        public string CNPJ { get; set; }
        public string Tipo { get; set; }
    }
}
