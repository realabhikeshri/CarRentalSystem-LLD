using CarRentalSystem_LLD.Enums;
using CarRentalSystem_LLD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Strategies.Pricing
{
    public class DailyPricingStrategy : IPricingStrategy
    {
        public decimal CalculatePrice(Car car, DateTime start, DateTime end)
        {
            var days = (decimal)Math.Ceiling((end - start).TotalDays);
            if (days <= 0) days = 1;
            var hourly = car.Type.GetBasePricePerHour();
            return hourly * 24m * days * 0.9m; // simple discount for daily
        }
    }
}
