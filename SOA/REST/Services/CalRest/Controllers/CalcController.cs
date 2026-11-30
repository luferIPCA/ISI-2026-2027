using Microsoft.AspNetCore.Mvc;
using CalRest.Model;

namespace CalRest.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CalcController : BrokerController
    {
        [HttpGet]
        [Route("soma/{x}/{y}")]
        public int Sum(int x, int y)
        {
            return x + y;
        }

        [HttpGet("sub/{x}/{y}")]
        public int Sub(int x, int y)
        {
            return x - y;
        }

        [HttpGet]
        [Route("both/{x}/{y}")]
        public Res SumSub(int x, int y)
        {
            Res aux= new Res();
            aux.Sub = x - y;
            aux.Sum = x + y;
            return aux;
        }
    }
}
