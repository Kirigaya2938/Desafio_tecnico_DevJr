using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGDesafio.Data;
using SGDesafio.Models;
using SGDesafio.DTOs;
using Swashbuckle.AspNetCore.Annotations;

namespace SGDesafio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpresasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmpresasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Empresas
        [HttpGet]
        [SwaggerOperation(Summary = "Listar empresas", Description = "Retorna todas as empresas cadastradas")]
        public async Task<ActionResult<IEnumerable<EmpresaResponseDTO>>> GetEmpresas()
        {
            // Retorna usando DTO para evitar expor dados desnecessários
            return await _context.Empresas
                .Select(e => new EmpresaResponseDTO
                {
                    Id = e.Id,
                    NomeFantasia = e.NomeFantasia,
                    CNPJ = e.CNPJ,
                    Tipo = e.Tipo
                })
                .ToListAsync();
        }

        // GET: api/Empresas/tipo/{tipo}
        [HttpGet("tipo/{tipo}")]
        [SwaggerOperation(Summary = "Buscar empresas por tipo", Description = "Retorna empresas filtradas pelo tipo informado")]
        public async Task<ActionResult<IEnumerable<EmpresaResponseDTO>>> GetEmpresasPorTipo(string tipo)
        {
            return await _context.Empresas
                .Where(e => e.Tipo == tipo)
                .Select(e => new EmpresaResponseDTO
                {
                    Id = e.Id,
                    NomeFantasia = e.NomeFantasia,
                    CNPJ = e.CNPJ,
                    Tipo = e.Tipo
                })
                .ToListAsync();
        }

        // POST: api/Empresas
        [HttpPost]
        [SwaggerOperation(Summary = "Adicionar empresa", Description = "Cadastra uma nova empresa no sistema")]
        public async Task<ActionResult<EmpresaResponseDTO>> PostEmpresa(EmpresaCreateDTO empresaDto)
        {
            if (string.IsNullOrWhiteSpace(empresaDto.NomeFantasia))
                return BadRequest("O nome fantasia é obrigatório.");

            if (await _context.Empresas.AnyAsync(e => e.CNPJ == empresaDto.CNPJ))
                return BadRequest("Já existe uma empresa cadastrada com este CNPJ.");

            var empresa = new Empresa
            {
                NomeFantasia = empresaDto.NomeFantasia,
                CNPJ = empresaDto.CNPJ,
                Tipo = empresaDto.Tipo
            };

            _context.Empresas.Add(empresa);
            await _context.SaveChangesAsync();

            var response = new EmpresaResponseDTO
            {
                Id = empresa.Id,
                NomeFantasia = empresa.NomeFantasia,
                CNPJ = empresa.CNPJ,
                Tipo = empresa.Tipo
            };

            return CreatedAtAction(nameof(GetEmpresas), new { id = empresa.Id }, response);
        }

        // PUT: api/Empresas/{id}
        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Atualizar empresa", Description = "Atualiza os dados de uma empresa existente")]
        public async Task<IActionResult> PutEmpresa(int id, EmpresaUpdateDTO empresaDto)
        {
            var empresa = await _context.Empresas.FindAsync(id);
            if (empresa == null)
                return NotFound();

            empresa.NomeFantasia = empresaDto.NomeFantasia;
            empresa.CNPJ = empresaDto.CNPJ;
            empresa.Tipo = empresaDto.Tipo;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Empresas/{id}
        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Remover empresa", Description = "Exclui uma empresa pelo ID")]
        public async Task<IActionResult> DeleteEmpresa(int id)
        {
            var empresa = await _context.Empresas.FindAsync(id);
            if (empresa == null)
                return NotFound();

            _context.Empresas.Remove(empresa);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
