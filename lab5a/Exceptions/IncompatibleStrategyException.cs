using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Exceptions
{
    internal class IncompatibleStrategyException : Exception
    {
        public IncompatibleStrategyException(string message) : base(message) { }
    }
}
