

using System.Reflection.Metadata;

namespace CalRest.Model
{
    public class User
    {

        int id;
        string email;

        public User() { }

        public User(string email)
        {
            this.email = email;
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        } 

        public string GetEmail()
        {
            return email;
        }

    }
}
