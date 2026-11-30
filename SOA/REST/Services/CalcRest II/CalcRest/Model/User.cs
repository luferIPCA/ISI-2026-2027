
/*
 * Serviço REST
 * Desenvolvido em aula
 * */

namespace CalcRest.Model
{
    public class User
    {
        int cod;
        string nome;
        int idade;

        public User() { nome = ""; }
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }
    }
}
