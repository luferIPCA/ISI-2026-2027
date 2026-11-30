using CalRest.Interfaces;
using CalRest.Repositories;
using CalRest.Model;

using Microsoft.AspNetCore.Mvc;

namespace CalRest.Controllers
{

    [Route("GereUsers")]
    [ApiController]
    public class UserController : BrokerController
    {
        //instancias de Repositories

        //protected static IUsers iu;

        public UserController() //singleton
        {
            if (users == null)
                users = new Users();
        }

        [HttpGet("All")]
        [Produces("application/xml")]
        public List<User> GetAll()
        {
            return users.GetAll();
        }

        [HttpPost("Insert")]
        public bool Insert(User u)
        {
            return users.Insert(u);
        }

        [HttpDelete("Del")]
        //[Route("del/{cod}")]
        public bool DeleteUser(int cod)
        {
            return users.Delete(cod);
        }

    }
}
