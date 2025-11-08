using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models
{
    internal class HotelAsset
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public double BasePrice { get; private set; }
        protected HotelAsset(int id, string name, double basePrice)
        {
            Id = id;
            Name = name;
            BasePrice = basePrice;
        }
    }
}
