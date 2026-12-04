using Chapter.WebApi.Models;
using Chapter.WebApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Chapter.WebApi.Controllers
{
    [ApiController]
    [Produces("application/json")]
    [Route("api/[controller]")]

    [Authorize]
    public class LivrosController : ControllerBase
    {
        private readonly ILivroRepository _livroRepository;

        public LivrosController(ILivroRepository livroRepository)
        {
            _livroRepository = livroRepository;
        }

        [HttpGet]
        public async Task<ActionResult<List<Livro>>> Listar()
        {
            var livros = await _livroRepository.ListarAsync();
            return Ok(livros);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Livro>> BuscarPorId(int id)
        {
            var livro = await _livroRepository.BuscarPorIdAsync(id);

            if (livro == null)
                return NotFound();

            return Ok(livro);
        }

        [HttpPost]
        public async Task<ActionResult<Livro>> Cadastrar(Livro livro)
        {
            await _livroRepository.CadastrarAsync(livro);
            return CreatedAtAction(nameof(BuscarPorId), new { id = livro.Id }, livro);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, Livro livro)
        {
            if (id != livro.Id)
                return BadRequest();

            var existente = await _livroRepository.BuscarPorIdAsync(id);

            if (existente == null)
                return NotFound();

            await _livroRepository.AtualizarAsync(livro);
            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> AtualizarParcial(
    int id, AtualizarLivroParcialRequest request)
        {
            var livro = await _livroRepository.BuscarPorIdAsync(id);

            if (livro == null)
                return NotFound();

            if (request.Titulo != null)
                livro.Titulo = request.Titulo;

            if (request.QuantidadePaginas.HasValue)
                livro.QuantidadePaginas = request.QuantidadePaginas.Value;

            if (request.Disponivel.HasValue)
                livro.Disponivel = request.Disponivel.Value;

            await _livroRepository.AtualizarAsync(livro);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var livro = await _livroRepository.BuscarPorIdAsync(id);

            if (livro == null)
                return NotFound();

            await _livroRepository.ExcluirAsync(livro);
            return NoContent();
        }
    }
}
