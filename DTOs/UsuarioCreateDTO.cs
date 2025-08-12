namespace SGDesafio.DTOs
{
    // Usado para criar um novo usuário
    public class UsuarioCreateDTO
    {
        public string Nome { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public string Perfil { get; set; } = string.Empty;
        public bool Ativo { get; set; }
        public int EmpresaId { get; set; }
    }
}
