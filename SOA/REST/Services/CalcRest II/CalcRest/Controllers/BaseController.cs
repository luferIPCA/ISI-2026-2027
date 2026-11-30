
/*
 * Serviço REST
 * Desenvolvido em aula
 * */

using Microsoft.AspNetCore.Mvc;
using CalcRest.Interfaces;
using CalcRest.Repositories;

namespace CalcRest.Controllers
{
    public class BaseController : ControllerBase
    {
        protected static IUsers iu;       //ATENçÂO

        public BaseController()
        {
            if (iu == null)
            {
                iu = new Users();
            }
        }

        //public IUsers 
    }
}
