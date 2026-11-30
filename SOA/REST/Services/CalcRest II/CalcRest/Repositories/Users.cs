
/*
 * Serviço REST
 * Desenvolvido em aula
 * */

using CalcRest.Interfaces;
using CalcRest.Model;

namespace CalcRest.Repositories
{
    public class Users : IUsers
    {
        List<User> turma;

        public Users()
        {
            if(turma==null)
                turma = new List<User>();
        }

        public bool InsereUser(User u)
        {
            if (turma.Contains(u)) return false;
            turma.Add(u);
            return true;
        }

        public List<User> GetAll()
        {
            return (turma.ToList()); //VER
        }

        public bool Clear()
        {
            turma.Clear(); return true;
        }
    }
}
