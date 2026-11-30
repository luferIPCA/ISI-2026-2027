
using CalRest.Interfaces;
using CalRest.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Net.NetworkInformation;

namespace CalRest.Controllers
{
    public class BrokerController : ControllerBase
    {
        protected static IUsers users;

        public BrokerController()
        {
            if (users==null)
                    users = new Users();
        }
    }
}
