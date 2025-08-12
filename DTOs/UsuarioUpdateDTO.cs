namespace SGDesafio.DTOs
{
    // Usado para atualizar (PUT/PATCH) um usuário
    public class UsuarioUpdateDTO
    {
        public string? Nome { get; set; }
        public string? CPF { get; set; }
        public string? Perfil { get; set; }
        public bool? Ativo { get; set; }
        public int? EmpresaId { get; set; }
    }
}
