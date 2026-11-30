using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GereUsersAula
{
    [DataContract]
    public partial class User
    {
        [DataMember(Name = "nome")]
        public string NomeJson
        {
            get { return Nome; }
            set { Nome = value; }
        }
    }
}
