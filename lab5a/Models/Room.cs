using lab5a.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models
{
    internal abstract class Room: HotelAsset, IResidential
    {
        public int Capacity { get; private set; }
        public double PricePerNight { get; private set; }
        protected Room(int id, string name, int capacity, double pricePerNight)
            : base(id, name, pricePerNight)
        {
            Capacity = capacity;
            PricePerNight = pricePerNight;
        }
    }
}
