using Chapter.WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Chapter.WebApi.Contexts
{
    // DbContext é a ponte entre o modelo de classe e o banco de dados
    public class ChapterContext : DbContext
    {
        public ChapterContext()
        {
        }

        public ChapterContext(DbContextOptions<ChapterContext> options)
            : base(options)
        {
        }

        // Vamos utilizar esse método para configurar o banco de dados
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Cada provedor tem sua sintaxe para especificação
                optionsBuilder.UseSqlServer(
                    "Data Source=DESKTOP-KHGHJ1M\\SQLEXPRESS; initial catalog=Chapter; Integrated Security=true");
            }
        }

        // DbSet representa as entidades utilizadas nas operações de leitura, criação, atualização e deleção
        public DbSet<Livro> Livros { get; set; }
    }
}