using lab5a.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models
{
    internal class ConferenceHall: HotelAsset, IRentableByHour
    {
        public int Capacity { get; private set; }
        public double HourlyRate { get; private set; }

        public ConferenceHall(int id, string name,  int capacity, double hourlyRate) : base(id, name, hourlyRate)
        {
            Capacity = capacity;
            HourlyRate = hourlyRate;
        }
    }
}
