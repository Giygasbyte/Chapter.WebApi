using Chapter.WebApi.Models;

namespace Chapter.WebApi.Repositories
{
    public interface ILivroRepository
    {
        Task<List<Livro>> ListarAsync();

        Task<Livro?> BuscarPorIdAsync(int id);

        Task CadastrarAsync(Livro livro);

        Task AtualizarAsync(Livro livro);

        Task ExcluirAsync(Livro livro);
    }
}