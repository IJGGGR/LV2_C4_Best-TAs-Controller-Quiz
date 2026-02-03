using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SV.Services
{
    public class SReverseIt : ISReverseIt
    {
        public string ReverseIt(string str)
        {
            return $"{str} -> {[.. str.ToCharArray().Reverse()]}";
        }
    }
}
