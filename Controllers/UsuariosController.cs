using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGDesafio.Data;
using SGDesafio.Models;
using SGDesafio.DTOs;
using Swashbuckle.AspNetCore.Annotations;

namespace SGDesafio.Controllers
{
    // Controlador responsável por gerenciar os usuários (colaboradores)
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Usuarios
        // Lista todos os usuários cadastrados com suas respectivas empresas.

        [HttpGet]
        [SwaggerOperation(Summary = "Listar usuários", Description = "Retorna todos os usuários cadastrados no sistema.")]
        public async Task<ActionResult<IEnumerable<UsuarioResponseDTO>>> GetUsuarios()
        {
            return await _context.Usuarios
                .Include(u => u.Empresa)
                .Select(u => new UsuarioResponseDTO
                {
                    Id = u.Id,
                    Nome = u.Nome,
                    CPF = u.CPF,
                    Perfil = u.Perfil,
                    Ativo = u.Ativo,
                    EmpresaId = u.EmpresaId,
                    NomeEmpresa = u.Empresa.NomeFantasia
                })
                .ToListAsync();
        }

        // GET: api/Usuarios/perfil/{perfil}
// Busca usuários filtrando pelo perfil (ex: Admin, CIO, etc.)
[HttpGet("perfil/{perfil}")]
[SwaggerOperation(
    Summary = "Buscar usuários por perfil",
    Description = "Retorna todos os usuários que possuem o perfil informado (ex: Admin, CIO, etc.)."
)]
public async Task<ActionResult<IEnumerable<UsuarioResponseDTO>>> GetUsuariosPorPerfil(string perfil)
{
    // Busca todos os usuários cujo perfil seja igual ao informado (ignora maiúsculas/minúsculas)
    var usuarios = await _context.Usuarios
        .Include(u => u.Empresa) // Inclui os dados da empresa para exibir o nome da empresa no retorno
        .Where(u => u.Perfil.ToLower() == perfil.ToLower())
        .Select(u => new UsuarioResponseDTO
        {
            Id = u.Id,
            Nome = u.Nome,
            CPF = u.CPF,
            Perfil = u.Perfil,
            Ativo = u.Ativo,
            EmpresaId = u.EmpresaId,
            NomeEmpresa = u.Empresa.NomeFantasia
        })
        .ToListAsync();

    // Se nenhum usuário for encontrado, retorna erro 404
    if (usuarios == null || usuarios.Count == 0)
        return NotFound("Nenhum usuário encontrado com esse perfil.");

    // Retorna a lista de usuários encontrados
    return usuarios;
}

        // GET: api/Usuarios/{id}
        // Busca um usuário pelo seu ID.

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Buscar usuário por ID", Description = "Retorna um usuário específico pelo seu ID.")]
        public async Task<ActionResult<UsuarioResponseDTO>> GetUsuario(int id)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Empresa)
                .Select(u => new UsuarioResponseDTO
                {
                    Id = u.Id,
                    Nome = u.Nome,
                    CPF = u.CPF,
                    Perfil = u.Perfil,
                    Ativo = u.Ativo,
                    EmpresaId = u.EmpresaId,
                    NomeEmpresa = u.Empresa.NomeFantasia
                })
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
                return NotFound("Usuário não encontrado.");

            return usuario;
        }

        // POST: api/Usuarios
        // Adiciona um novo usuário.
        
        [HttpPost]
        [SwaggerOperation(Summary = "Adicionar usuário", Description = "Cadastra um novo usuário no sistema.")]
        public async Task<ActionResult<UsuarioResponseDTO>> PostUsuario([FromBody] UsuarioCreateDTO usuarioDto)
        {
            if (string.IsNullOrWhiteSpace(usuarioDto.Nome))
                return BadRequest("O nome é obrigatório.");
            if (string.IsNullOrWhiteSpace(usuarioDto.CPF))
                return BadRequest("O CPF é obrigatório.");
            if (usuarioDto.EmpresaId <= 0)
                return BadRequest("O ID da empresa é obrigatório.");

            if (await _context.Usuarios.AnyAsync(u => u.CPF == usuarioDto.CPF && u.EmpresaId == usuarioDto.EmpresaId))
                return BadRequest("Já existe um usuário com este CPF nesta empresa.");

            var empresaExiste = await _context.Empresas.AnyAsync(e => e.Id == usuarioDto.EmpresaId);
            if (!empresaExiste)
                return BadRequest("A empresa informada não existe.");

            var usuario = new Usuario
            {
                Nome = usuarioDto.Nome,
                CPF = usuarioDto.CPF,
                Perfil = usuarioDto.Perfil,
                Ativo = usuarioDto.Ativo,
                EmpresaId = usuarioDto.EmpresaId
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            var usuarioResponse = new UsuarioResponseDTO
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                CPF = usuario.CPF,
                Perfil = usuario.Perfil,
                Ativo = usuario.Ativo,
                EmpresaId = usuario.EmpresaId,
                NomeEmpresa = (await _context.Empresas.FindAsync(usuario.EmpresaId))?.NomeFantasia
            };

            return CreatedAtAction(nameof(GetUsuario), new { id = usuario.Id }, usuarioResponse);
        }

        // PUT: api/Usuarios/{id}
        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Atualizar usuário", Description = "Atualiza os dados completos de um usuário existente.")]
        public async Task<IActionResult> PutUsuario(int id, UsuarioCreateDTO usuarioDto)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound("Usuário não encontrado.");

            if (await _context.Usuarios.AnyAsync(u => u.CPF == usuarioDto.CPF && u.EmpresaId == usuarioDto.EmpresaId && u.Id != id))
                return BadRequest("Já existe outro usuário com este CPF nesta empresa.");

            usuario.Nome = usuarioDto.Nome;
            usuario.CPF = usuarioDto.CPF;
            usuario.Perfil = usuarioDto.Perfil;
            usuario.Ativo = usuarioDto.Ativo;
            usuario.EmpresaId = usuarioDto.EmpresaId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PATCH: api/Usuarios/{id}
        [HttpPatch("{id}")]
        [SwaggerOperation(Summary = "Atualizar parcialmente usuário", Description = "Permite atualizar apenas os campos desejados de um usuário.")]
        public async Task<IActionResult> PatchUsuario(int id, [FromBody] UsuarioUpdateDTO usuarioDto)
        {
            var usuarioExistente = await _context.Usuarios.FindAsync(id);
            if (usuarioExistente == null)
                return NotFound("Usuário não encontrado.");

            if (!string.IsNullOrWhiteSpace(usuarioDto.Nome))
                usuarioExistente.Nome = usuarioDto.Nome;

            if (!string.IsNullOrWhiteSpace(usuarioDto.CPF))
            {
                if (await _context.Usuarios.AnyAsync(u => u.CPF == usuarioDto.CPF && u.EmpresaId == usuarioExistente.EmpresaId && u.Id != id))
                    return BadRequest("Já existe um usuário com este CPF nesta empresa.");
                usuarioExistente.CPF = usuarioDto.CPF;
            }

            if (!string.IsNullOrWhiteSpace(usuarioDto.Perfil))
                usuarioExistente.Perfil = usuarioDto.Perfil;

            if (usuarioDto.Ativo.HasValue)
                usuarioExistente.Ativo = usuarioDto.Ativo.Value;

            if (usuarioDto.EmpresaId.HasValue && usuarioDto.EmpresaId.Value != usuarioExistente.EmpresaId)
            {
                var empresaExiste = await _context.Empresas.AnyAsync(e => e.Id == usuarioDto.EmpresaId.Value);
                if (!empresaExiste)
                    return BadRequest("A empresa informada não existe.");
                usuarioExistente.EmpresaId = usuarioDto.EmpresaId.Value;
            }

            await _context.SaveChangesAsync();
            return Ok(usuarioExistente);
        }

        // PATCH: api/Usuarios/{id}/{cpf}/status
        [HttpPatch("{id}/{cpf}/status")]
        [SwaggerOperation(Summary = "Alterar status do usuário", Description = "Ativa ou desativa um usuário verificando ID e CPF.")]
        public async Task<IActionResult> AlterarStatus(int id, string cpf, [FromQuery] bool ativo)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id && u.CPF == cpf);
            if (usuario == null)
                return NotFound("Usuário não encontrado para o ID e CPF informados.");

            usuario.Ativo = ativo;
            await _context.SaveChangesAsync();

            return Ok($"Status do usuário atualizado para: {(ativo ? "Ativo" : "Desligado")}.");
        }

        // DELETE: api/Usuarios/{id}
        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Remover usuário", Description = "Exclui um usuário pelo seu ID.")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound("Usuário não encontrado.");

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
