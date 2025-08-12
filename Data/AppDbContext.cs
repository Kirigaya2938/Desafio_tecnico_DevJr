using Microsoft.EntityFrameworkCore; // Necessário para trabalhar com o Entity Framework Core
using SGDesafio.Models; // Para reconhecer as classes Empresa e Usuario

namespace SGDesafio.Data
{
    // AppDbContext é a classe que faz a ponte entre as Models e o Banco de Dados
    public class AppDbContext : DbContext
    {
        // Construtor que recebe as opções de configuração
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Tabelas que serão criadas no banco (DbSet representa uma tabela)
        public DbSet<Empresa> Empresas { get; set; } // Tabela Empresas
        public DbSet<Usuario> Usuarios { get; set; } // Tabela Usuarios

        // Configuração extra para definir regras específicas
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Define que o campo CPF é único por EmpresaId
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => new { u.CPF, u.EmpresaId })
                .IsUnique();

            // Define que o campo CNPJ é único para empresas
            modelBuilder.Entity<Empresa>()
                .HasIndex(e => e.CNPJ)
                .IsUnique();
        }
    }
}
