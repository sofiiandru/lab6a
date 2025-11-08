using lab5a.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Interfaces
{
    internal interface IPricingStrategy
    {
        double CalculatePrice(HotelAsset asset, int quantity, DateOnly startDate);
    }
}
