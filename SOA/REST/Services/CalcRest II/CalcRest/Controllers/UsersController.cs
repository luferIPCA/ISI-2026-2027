
/*
 * Serviço REST
 * Desenvolvido em aula
 * */

using Microsoft.AspNetCore.Mvc;
using CalcRest.Model;
using CalcRest.DTO;

namespace CalcRest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : BaseController
    {
        [HttpGet]
        [Route("/all")]             // /all
        [Route("all")]              // /api/Users/all
        [Route("ListUsers")]        // /api/Users/ListUsers
        public List<User> All()
        {
            return iu.GetAll();
        }

        [HttpPost]
        [Route("InsereUser")]
        public bool Insere(User u)
        {
            return (iu.InsereUser(u));
        }

        [HttpPost]
        [Route("InsereUserDTO")]
        public bool InsereDTO(UserDTO u)
        {
            User user = new User();
            user.Nome = u.Nome;
            return (iu.InsereUser(user));
        }

        [HttpDelete("Clear")]
        public bool LimparUsers()
        {
            return iu.Clear();
        }
    }
}
