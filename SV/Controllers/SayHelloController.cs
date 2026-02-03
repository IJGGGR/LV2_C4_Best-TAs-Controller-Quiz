using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SV.Services;

namespace SV.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SayHelloController(ISSayHello svc) : ControllerBase
    {
        private readonly ISSayHello _svc = svc;

        [HttpGet("{YourName}")]
        public string SayHello(
            [FromRoute(Name = "YourName")]
            string str
        )
        {
            return _svc.SayHello(str);
        }
    }
}
