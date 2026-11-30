
/*
 * Serviço REST
 * Desenvolvido em aula
 * */

using Microsoft.AspNetCore.Mvc;

using CalcRest.Model;

namespace CalcRest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalcController : ControllerBase
    {
        [HttpGet("soma/{x}/{y}")]
        public int Sum(int x, int y)
        {
            return x + y;
        }

        //invocar com https://localhost:7284/api/Calc/somaRestLess?x=2&y=3
        [HttpGet("somaRestLess")]
        public int SumRestLess(int x, int y)
        {
            return x + y;
        }

        [HttpGet]
        [Route("Subt/{x}/{y}")]
        public int Sub(int x, int y)
        {
            return x - y;
        }

        [HttpGet]
        [Route("ambos/{x}/{y}")]
        public Res SumESub(int x, int y)
        {
            Res aux = new Res();
            aux.Soma = x + y;
            aux.Sub = x - y;
            return aux;
        }
    }
}
