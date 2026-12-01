using Chapter.WebApi.Models;

namespace Chapter.WebApi.Interfaces
{
    public interface IUsuarioRepository
    {
        Usuario BuscarPorEmail(string email);
        void Cadastrar(Usuario usuario);
    }
}
