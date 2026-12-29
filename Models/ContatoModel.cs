using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models
{
    public class ContatoModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage="Digite o nome do contato")]
        public string Nome { get; set; }
        [Required(ErrorMessage = "Digite o email do contato")]
        [EmailAddress(ErrorMessage ="O email informado está inválido")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Digite o número do contato")]
        [Phone(ErrorMessage ="O número informado está inválido")]
        public string Celular { get; set; }

    }
}
