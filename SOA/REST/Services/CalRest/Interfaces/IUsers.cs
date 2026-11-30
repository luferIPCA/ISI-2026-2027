using CalRest.Model;
using CalRest.Repositories;

namespace CalRest.Interfaces
{
    public interface IUsers
    {
        bool Existe(int id);

        bool Insert(User u);

        public List<User> GetAll();

        bool Delete(int cod);
    }
}
