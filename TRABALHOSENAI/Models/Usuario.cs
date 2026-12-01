using System.ComponentModel.DataAnnotations;

namespace Chapter.WebApi.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        [StringLength(255)]
        public string Email { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [StringLength(120)]
        public string Senha { get; set; }
    }
}
