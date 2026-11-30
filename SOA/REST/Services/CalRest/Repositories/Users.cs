using CalRest.Model;
using CalRest.Interfaces;

namespace CalRest.Repositories
{
    public class Users : IUsers
    {
        private List<User> users;

        public Users()
        {
            if (users == null)
                users = new List<User>();
        }

        public bool Existe(int id)
        {
            foreach (User u in users)
            {
                if (u.Id == id) return true;
            }
            return false;
        }

        public bool Insert(User u)
        {
            User aux = u as User;
            if (users.Contains(aux)) return false;
            users.Add(aux);
            return true;
        }

        public List<User> GetAll()
        {
            return new List<User>(users);   //Copia do original
        }

        public bool Delete(int c)
        {
            return (users.RemoveAll(u => u.Id == c)>0);           
        }
    }
}
