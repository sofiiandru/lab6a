using lab5a.Interfaces;
using lab5a.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//для номерів - вихідні дорожчі на 15%, літом дорожчі на 20%, конференцзал - вихідні дешевші на 10% 
namespace lab5a.Strategies
{
    internal class SeasonalPricing : IPricingStrategy
    {
        public double CalculatePrice(HotelAsset asset, int quantity, DateOnly startDate)
        {
            double basePrice;
            if (asset is IResidential residential)
            {
                basePrice = residential.PricePerNight;
                DayOfWeek day = startDate.DayOfWeek;
                if (day == DayOfWeek.Friday || day == DayOfWeek.Saturday)
                {
                    basePrice *= 1.15;
                }

                int month = startDate.Month;
                if (month >= 6 && month <= 8)
                {
                    basePrice *= 1.20;
                }
                return basePrice * quantity;
            }
            if (asset is IRentableByHour rentable)
            {
                basePrice = rentable.HourlyRate;
                DayOfWeek day = startDate.DayOfWeek;
                if (day == DayOfWeek.Saturday || day == DayOfWeek.Sunday)
                {
                    basePrice *= 0.9;
                }

                return basePrice * quantity;
            }
            throw new InvalidOperationException("Цей актив не можна використовувати для розрахунку ціни.");

        }
    }
}
