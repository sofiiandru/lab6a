using lab5a.Interfaces;
using lab5a.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Strategies
{
    internal class StandardPricing : IPricingStrategy
    {
        public double CalculatePrice(HotelAsset asset, int quantity, DateOnly startDate)
        {
            if (asset is IResidential residential)
            {
                return residential.PricePerNight * quantity;
            }
            if (asset is IRentableByHour rentable)
            {
                return rentable.HourlyRate * quantity;
            }
            throw new InvalidOperationException("Цей актив не можна використовувати для розрахунку ціни.");
        }
    }
}
