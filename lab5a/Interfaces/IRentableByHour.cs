using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Interfaces
{
    internal interface IRentableByHour
    {
        int Capacity { get; }
        double HourlyRate { get; }
    }
}
