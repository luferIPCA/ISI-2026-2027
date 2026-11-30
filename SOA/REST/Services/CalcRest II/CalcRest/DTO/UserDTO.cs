using System.ComponentModel.DataAnnotations;

namespace CalcRest.DTO
{
    public class UserDTO
    {
        string nome;
        int idade;

        public UserDTO() { nome = ""; idade = 0; }

        [Required]
        [StringLength(100)]
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        [Range(0, 120, ErrorMessage = "A idade deve estar entre 0 e 120 anos.")]
        public int Idade
        {
            get { return idade; }
            set { idade = value; }
        }
    }
}
