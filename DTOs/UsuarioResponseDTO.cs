namespace SGDesafio.DTOs
{
    public class UsuarioResponseDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string CPF { get; set; }
        public string Perfil { get; set; }
        public bool Ativo { get; set; }
        public int EmpresaId { get; set; }

        // Campo para exibir o nome da empresa associada
        public string NomeEmpresa { get; set; }
    }
}
