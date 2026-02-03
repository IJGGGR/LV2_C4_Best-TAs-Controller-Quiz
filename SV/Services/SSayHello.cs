using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SV.Services
{
    public class SSayHello : ISSayHello
    {
        public string SayHello(string str)
        {
            return $"Hello {str}";
        }
    }
}
