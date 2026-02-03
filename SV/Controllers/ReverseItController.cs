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
    public class ReverseItController(ISReverseIt svc) : ControllerBase
    {
        private readonly ISReverseIt _svc = svc;

        [HttpGet("{StringToReverse}")]
        public string ReverseIt(
            [FromRoute(Name = "StringToReverse")]
            string str
        )
        {
            return _svc.ReverseIt(str);
        }
    }
}
