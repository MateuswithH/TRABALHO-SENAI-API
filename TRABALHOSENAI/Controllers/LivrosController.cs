using System.Collections.Generic;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.WebApi.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class LivrosController : ControllerBase
    {
        private readonly ILivroRepository _repository;

        public LivrosController(ILivroRepository repository)
        {
            _repository = repository;
        }

        /// <summary>Lista todos os livros.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<Livro>), StatusCodes.Status200OK)]
        public IActionResult Listar()
        {
            return Ok(_repository.Listar());
        }

        /// <summary>Busca um livro pelo Id.</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Livro), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult BuscarPorId(int id)
        {
            Livro livro = _repository.BuscarPorId(id);
            if (livro == null) return NotFound(new { mensagem = "Livro não encontrado." });
            return Ok(livro);
        }

        /// <summary>Cadastra um novo livro (requer autenticação).</summary>
        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(Livro), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult Cadastrar(Livro livro)
        {
            _repository.Cadastrar(livro);
            return CreatedAtAction(nameof(BuscarPorId), new { id = livro.Id }, livro);
        }

        /// <summary>Atualiza um livro existente (requer autenticação).</summary>
        [Authorize]
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Atualizar(int id, Livro livro)
        {
            if (!_repository.Atualizar(id, livro))
                return NotFound(new { mensagem = "Livro não encontrado." });
            return NoContent();
        }

        /// <summary>Exclui um livro (requer autenticação).</summary>
        [Authorize]
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Deletar(int id)
        {
            if (!_repository.Deletar(id))
                return NotFound(new { mensagem = "Livro não encontrado." });
            return NoContent();
        }
    }
}
