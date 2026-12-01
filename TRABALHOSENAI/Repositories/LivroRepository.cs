using System.Collections.Generic;
using System.Linq;
using Chapter.WebApi.Contexts;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;

namespace Chapter.WebApi.Repositories
{
    public class LivroRepository : ILivroRepository
    {
        private readonly ChapterContext _context;

        public LivroRepository(ChapterContext context)
        {
            _context = context;
        }

        public List<Livro> Listar()
        {
            return _context.Livros.ToList();
        }

        public Livro BuscarPorId(int id)
        {
            return _context.Livros.Find(id);
        }

        public void Cadastrar(Livro livro)
        {
            _context.Livros.Add(livro);
            _context.SaveChanges();
        }

        public bool Atualizar(int id, Livro livro)
        {
            Livro existente = _context.Livros.Find(id);
            if (existente == null) return false;

            existente.Titulo = livro.Titulo;
            existente.QuantidadePaginas = livro.QuantidadePaginas;
            existente.Disponivel = livro.Disponivel;

            _context.SaveChanges();
            return true;
        }

        public bool Deletar(int id)
        {
            Livro existente = _context.Livros.Find(id);
            if (existente == null) return false;

            _context.Livros.Remove(existente);
            _context.SaveChanges();
            return true;
        }
    }
}
