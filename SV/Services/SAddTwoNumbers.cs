using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SV.Services
{
    public class SAddTwoNumbers : ISAddTwoNumbers
    {
        public string AddTwoNumbers(double one, double two)
        {
            return $"{one} + {two} = {one + two}";
        }
    }
}
