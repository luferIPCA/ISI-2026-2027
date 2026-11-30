
/*
 * Serviço REST
 * Desenvolvido em aula
 * */

using CalcRest.Model;

namespace CalcRest.Interfaces
{
    public interface IUsers
    {
        bool InsereUser(User u);
        List<User> GetAll();
        public bool Clear();
    }
}
