using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models
{
    internal class SuiteRoom : Room
    {
        public SuiteRoom(int id, int capacity, double pricePerNight) : base(id, "SuiteRoom", capacity, pricePerNight)
        {
        }
    }
}
