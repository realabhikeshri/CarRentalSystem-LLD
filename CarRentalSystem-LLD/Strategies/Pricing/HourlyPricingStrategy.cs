using CarRentalSystem_LLD.Enums;
using CarRentalSystem_LLD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Strategies.Pricing
{
    public class HourlyPricingStrategy : IPricingStrategy
    {
        public decimal CalculatePrice(Car car, DateTime start, DateTime end)
        {
            var hours = (decimal)Math.Ceiling((end - start).TotalHours);
            if (hours <= 0) hours = 1;
            return car.Type.GetBasePricePerHour() * hours;
        }
    }
}
