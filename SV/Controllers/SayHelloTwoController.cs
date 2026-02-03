using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SV.Models;
using SV.Services;

namespace SV.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SayHelloTwoController(ISSayHelloTwo svc) : ControllerBase
    {
        private readonly ISSayHelloTwo _svc = svc;

        [HttpPut]
        public string ReverseIt(
            [FromBody]
            MSayHelloTwo obj
        )
        {
            return _svc.SayHelloTwo(obj.YourName);
        }
    }
}
