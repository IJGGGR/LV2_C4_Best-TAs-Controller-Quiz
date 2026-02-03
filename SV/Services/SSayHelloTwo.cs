using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SV.Services
{
    public class SSayHelloTwo : ISSayHelloTwo
    {
        public string SayHelloTwo(string str)
        {
            return $"Hello {str}";
        }
    }
}
