using Chapter.WebApi.Context;
using Chapter.WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Chapter.WebApi.Repositories
{
    public class LivroRepository : ILivroRepository
    {
        private readonly ChapterContext _context;

        public LivroRepository(ChapterContext context)
        {
            _context = context;
        }

        public async Task<List<Livro>> ListarAsync()
        {
            return await _context.Livros.ToListAsync();
        }

        public async Task<Livro?> BuscarPorIdAsync(int id)
        {
            return await _context.Livros.FindAsync(id);
        }

        public async Task CadastrarAsync(Livro livro)
        {
            _context.Livros.Add(livro);
            await _context.SaveChangesAsync();
        }


        public async Task AtualizarAsync(Livro livro)
        {
            var livroExistente = await _context.Livros.FindAsync(livro.Id);

            if (livroExistente != null)
            {
                livroExistente.Titulo = livro.Titulo;
                livroExistente.QuantidadePaginas = livro.QuantidadePaginas;
                livroExistente.Disponivel = livro.Disponivel;

                await _context.SaveChangesAsync();
            }
        }


        public async Task ExcluirAsync(Livro livro)
        {
            _context.Livros.Remove(livro);
            await _context.SaveChangesAsync();
        }
    }
}